var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("drycleaning-postgres-data");

var dryCleaningDb = postgres.AddDatabase("drycleaningdb");

var api = builder.AddProject<Projects.DryCleaning_Api>("drycleaning-api")
    .WithReference(dryCleaningDb)
    .WaitFor(dryCleaningDb);

builder.AddProject<Projects.DryCleaning_DataGenerator>("drycleaning-generator")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();