namespace TransactionsMicroservice.IntegrationTests.Infrastructure;

[CollectionDefinition("Integration")]
public sealed class IntegrationTestCollection : ICollectionFixture<PostgresContainerFixture> { }
