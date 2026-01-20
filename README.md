Za pokretanje aplikacije potrebno je namjestiti ConnectionString u appsettingsu (Server).
Prije pokretanja potrebno pokrenuti migracije baze podataka naredbom:
dotnet ef database update --project Repository --startup-project API --context QuizMakerContext