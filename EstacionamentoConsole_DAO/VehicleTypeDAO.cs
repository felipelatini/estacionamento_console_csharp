using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_DAO
{
    public class VehicleTypeDAO
    {
        public static Result Delete(List<VehicleType> lVehicleType, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("vehicleType.txt", ""))) Directory.CreateDirectory(path.Replace("vehicleType.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    foreach(VehicleType vehicleType in lVehicleType) 
                    { 
                        writer.WriteLine(vehicleType.Description +"#"+ vehicleType.NumberParkingSpaces); 
                    }
                }

                result.Success = true;
                result.ResultObject = lVehicleType;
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

        public static Result Insert(VehicleType vehicleType, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("vehicleType.txt", ""))) Directory.CreateDirectory(path.Replace("vehicleType.txt", ""));

                using (StreamWriter writer = new(path, append: true)) 
                { writer.WriteLine(vehicleType.Description +"#"+ vehicleType.NumberParkingSpaces); }

                result.Success = true;
                result.ResultObject = vehicleType;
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
                List<VehicleType> lVehicleType = [];

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("vehicleType.txt", ""))) Directory.CreateDirectory(path.Replace("vehicleType.txt", ""));
                if (!File.Exists(path)) throw new Exception("Arquivo (vehicleType.txt) não encontrado!!!");

                var lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                    foreach (var line in lines) 
                    { 
                        if (!string.IsNullOrEmpty(line.Trim().ToUpper()))
                        {
                            try
                            {
                                string[] aLine = line.Split('#');
                                if (aLine.Length != 2) throw new Exception("Tipo do veículo inválido.");

                                VehicleType type = new()
                                {
                                    Description = aLine[0],
                                    NumberParkingSpaces = Convert.ToInt32(aLine[1])
                                };

                                lVehicleType.Add(type);
                            }
                            catch { }
                        }                            
                    }

                result.Success = true;
                result.ResultObject = lVehicleType;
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

        public static Result Update(List<VehicleType> lVehicleType, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("vehicleType.txt", ""))) Directory.CreateDirectory(path.Replace("vehicleType.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    foreach(VehicleType vehicleType in lVehicleType) 
                    { writer.WriteLine(vehicleType.Description +"#"+ vehicleType.NumberParkingSpaces); }
                }

                result.Success = true;
                result.ResultObject = lVehicleType;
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