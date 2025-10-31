using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_DAO
{
    public class MonthlyPayerDAO
    {
        public static Result Delete(List<MonthlyPayer> lMonthlyPayer, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("monthlyPayer.txt", ""))) Directory.CreateDirectory(path.Replace("monthlyPayer.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    foreach(MonthlyPayer monthlyPayer in lMonthlyPayer) 
                    {
                        monthlyPayer.Vehicle ??= new();
                        monthlyPayer.Vehicle.VehicleType ??= new();

                        writer.WriteLine(monthlyPayer.Vehicle.VehicleType.Description +"#"+ monthlyPayer.Vehicle.LicensePlate +"#"+ 
                            monthlyPayer.Vehicle.Description +"#"+  monthlyPayer.Name +"#"+ monthlyPayer.EndDate +"#"+ 
                                monthlyPayer.Value.ToString("N2")); 
                    }
                }

                result.Success = true;
                result.ResultObject = lMonthlyPayer;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = ex.Message;
            }

            return result;
        }

        public static Result Insert(MonthlyPayer monthlyPayer, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("monthlyPayer.txt", ""))) Directory.CreateDirectory(path.Replace("monthlyPayer.txt", ""));

                monthlyPayer.Vehicle ??= new();
                monthlyPayer.Vehicle.VehicleType ??= new();

                using (StreamWriter writer = new(path, append: true)) 
                { 
                    writer.WriteLine(monthlyPayer.Vehicle.VehicleType.Description +"#"+ monthlyPayer.Vehicle.LicensePlate +"#"+ 
                        monthlyPayer.Vehicle.Description +"#"+  monthlyPayer.Name +"#"+ monthlyPayer.EndDate +"#"+ monthlyPayer.Value.ToString("N2"));
                }

                result.Success = true;
                result.ResultObject = monthlyPayer;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = ex.Message;
            }

            return result;
        }

        public static Result Select(string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();
                List<MonthlyPayer> lMonthlyPayer = [];

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("monthlyPayer.txt", ""))) Directory.CreateDirectory(path.Replace("monthlyPayer.txt", ""));
                if (!File.Exists(path)) throw new Exception("Arquivo (monthlyPayer.txt) não encontrado!!!");

                var lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                    foreach (var line in lines) 
                    { 
                        if (!string.IsNullOrEmpty(line.Trim().ToUpper()))
                        {
                            try
                            {
                                string[] aLine = line.Split("#");
                                if (aLine.Length != 6) throw new Exception("Registro inválido");

                                MonthlyPayer monthlyPayer = new()
                                {
                                    Vehicle = new() { VehicleType = new() { Description = aLine[0] }, LicensePlate = aLine[1], Description = aLine[2] },
                                    Name = aLine[3],
                                    EndDate = Convert.ToDateTime(Convert.ToDateTime(aLine[4]).ToString("dd/MM/yyyy")),
                                    Value = Convert.ToDouble(aLine[5])
                                };

                                lMonthlyPayer.Add(monthlyPayer); 
                            }
                            catch { }
                        }
                    }

                result.Success = true;
                result.ResultObject = lMonthlyPayer;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = ex.Message;
            }

            return result;
        }

        public static Result Update(List<MonthlyPayer> lMonthlyPayer, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("monthlyPayer.txt", ""))) Directory.CreateDirectory(path.Replace("monthlyPayer.txt", ""));

                using (StreamWriter writer = new(path, append: false))
                { 
                    foreach(MonthlyPayer monthlyPayer in lMonthlyPayer) 
                    { 
                        monthlyPayer.Vehicle ??= new();
                        monthlyPayer.Vehicle.VehicleType ??= new();

                        writer.WriteLine(monthlyPayer.Vehicle.VehicleType.Description +"#"+ monthlyPayer.Vehicle.LicensePlate +"#"+ 
                            monthlyPayer.Vehicle.Description +"#"+ monthlyPayer.Name +"#"+ monthlyPayer.EndDate +"#"+ monthlyPayer.Value.ToString("N2")); 
                    }
                }

                result.Success = true;
                result.ResultObject = lMonthlyPayer;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = ex.Message;
            }

            return result;
        }
    }
}