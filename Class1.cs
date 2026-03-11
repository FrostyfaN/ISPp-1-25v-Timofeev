using System.ComponentModel.Design;

namespace TimonConverter
{
    public class Converter2
    {
        public List<string> History = new List<string>();

        public double CTF(double c)
        {
            double result = c * 9 / 5 + 32;
            History.Add($"{c} C -> {result} F");
            return result;
        }

        public double FTC(double f)
        {
            if (f < 0)
            {
                double result = (f - 32) * 5 / 9;
                History.Add($"{f} F -> {result} C");
                return result;
            }
            else return 0;
        }

        public double MTP(double m)
        {
            {
                double result = m / 0.1778;
                History.Add($"{m} m -> {result} пядей");
                return result;
            }
        }

        public double PTM(double p)
        {
            {
                double result = p * 0.1778;
            History.Add($"{p} пядей -> {result} m");
            return result;
            }
        }

        public double KTP(double kg)
        {
            double result = kg * 2.204;
            History.Add($"{kg} kg -> {result} фунты");
            return result;
        }

        public double PTK(double pounds)
        {
            double result = pounds / 2.204;
            History.Add($"{pounds} фунтов -> {result} kg");
            return result;
        }

        public void ClearHistory()
        {
            History.Clear();
        }
    }
}
