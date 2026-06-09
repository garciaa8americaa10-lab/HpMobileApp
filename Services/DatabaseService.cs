using SQLite;
using HpMobileApp.Models;

namespace HpMobileApp.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database =
                new SQLiteAsyncConnection(dbPath);

            // Crear tablas
            _database.CreateTableAsync<Paciente>();

            _database.CreateTableAsync<Analisis>();

            _database.CreateTableAsync<Configuracion>();
        }

        // ==========================
        // PACIENTES
        // ==========================

        public Task<List<Paciente>>
            ObtenerPacientes()
        {
            return _database  .Table<Paciente>()  .ToListAsync();
        }

        public Task<int>
            GuardarPaciente(  Paciente paciente)
        {
            return _database   .InsertAsync(paciente);
        }

        public async Task<int>
     EliminarPaciente(Paciente paciente)
        {
            // Eliminar todos los análisis asociados
            await _database
                .Table<Analisis>()
                .DeleteAsync(
                    x => x.PacienteId == paciente.Id);

            // Eliminar paciente
            return await _database
                .DeleteAsync(paciente);
        }

        // ==========================
        // ANALISIS
        // ==========================

        public Task<List<Analisis>>
            ObtenerAnalisis()
        {
            return _database
                .Table<Analisis>()
                .ToListAsync();
        }

        public Task<int>
            GuardarAnalisis(
                Analisis analisis)
        {
            return _database
                .InsertAsync(analisis);
        }

        // ==========================
        // CONFIGURACION
        // ==========================

        public Task<int>
            GuardarConfiguracion(
                Configuracion configuracion)
        {
            return _database
                .InsertOrReplaceAsync(
                    configuracion);
        }

        public Task<Configuracion>
            ObtenerConfiguracion()
        {
            return _database
                .Table<Configuracion>()
                .FirstOrDefaultAsync();
        }
        public Task<List<Analisis>>
         ObtenerAnalisisPaciente(
        string pacienteId)
        {
            return _database
                .Table<Analisis>()
                .Where(
                x =>
                x.PacienteId ==
                pacienteId)
                .ToListAsync();
        }

     
    }
}