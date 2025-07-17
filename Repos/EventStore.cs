using BankAccountES.Models;
using static BankAccountES.Extensions.FunctionalExtensions;

namespace BankAccountES.Repos;

public static class Store
{

    private static DocumentStore BuildDocumentStore()
    => DocumentStore.For(opt =>
    {
        opt.Connection(Config.BuildConnectionString());
        opt.UseSystemTextJsonForSerialization();

        // Register the aggregation
        opt.Projections.Add<BankAccountAggregation>(ProjectionLifecycle.Inline);

        // Auto-create schema in development
        opt.AutoCreateSchemaObjects = Weasel.Core.AutoCreate.CreateOrUpdate;
    });

    #region Write Operations

    public static Task<Option<T>> StartAndReturn<T>(IEvent evt) where T : notnull
        => Connect(sess => sess.StartStream<T>(evt));

    public static Task<Option<T>> AppendAndReturn<T>(IAppendingEvent evt) where T : notnull
        => Connect(sess => sess.AppendEvent<T>(evt));

    #endregion

    #region Read Operations

    public static Task<Option<T>> Load<T>(Guid id) where T : class
        => Connect(sess => sess.LoadAsync<T>(id).MapToOption());

    public static Task<IReadOnlyList<T>> Query<T>() where T : class
        => Connect(sess => sess.Query<T>().ToListAsync());

    public static Task<IReadOnlyList<T>> Query<T>(System.Linq.Expressions.Expression<Func<T, bool>> filter) where T : class
        => Connect(sess => sess.Query<T>().Where(filter).ToListAsync());

    #endregion

    #region Connection Helpers

    private static async Task<R> Connect<R>(Func<IDocumentSession, Task<R>> f)
    {
        await using var session = BuildDocumentStore().LightweightSession();
        var result = await f(session);
        if (session?.Connection != null)
            await session.Connection.CloseAsync();
        return result;
    }

    #endregion

    #region Session Extension Methods

    private static async Task<Option<T>> StartStream<T>(this IDocumentSession session, IEvent evt) where T : notnull
    {
        session.Events.StartStream(evt.Id, evt);
        await session.SaveChangesAsync();
        var result = await session.LoadAsync<T>(evt.Id);
        return result.ToOption();
    }

    private static async Task<Option<T>> AppendEvent<T>(this IDocumentSession session, IAppendingEvent evt) where T : notnull
    {
        session.Events.Append(evt.Id, evt);
        await session.SaveChangesAsync();
        var result = await session.LoadAsync<T>(evt.Id);
        return result.ToOption();
    }

    #endregion
}