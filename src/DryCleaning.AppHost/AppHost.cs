var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("drycleaning-postgres-data");

var dryCleaningDb = postgres.AddDatabase("drycleaningdb");

builder.AddProject<Projects.DryCleaning_Api>("drycleaning-api")
    .WithReference(dryCleaningDb)
    .WaitFor(dryCleaningDb);

builder.Build().Run();