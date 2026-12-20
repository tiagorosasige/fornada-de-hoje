namespace App.Models
{
    /// <summary>Datas no horário de Brasília, qualquer que seja o fuso do servidor.</summary>
    public static class Brasilia
    {
        private static readonly TimeZoneInfo Fuso = BuscarFuso();

        public static DateTime Hoje => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Fuso).Date;

        private static TimeZoneInfo BuscarFuso()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
            }
            catch (TimeZoneNotFoundException)
            {
                // Nome do mesmo fuso em Windows sem os nomes IANA.
                return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            }
        }
    }
}
