using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_DAO
{
    public class RegistrationDAO
    {
        public static Result Insert(Registration registration, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("registration.txt", ""))) Directory.CreateDirectory(path.Replace("registration.txt", ""));

                registration.User ??= new();
                registration.Vehicle ??= new();
                registration.Vehicle.VehicleType ??= new();

                string sEntryDate = "";
                if (registration.EntryDate != new DateTime()) sEntryDate = registration.EntryDate.ToString("dd/MM/yyyy HH:mm:ss");

                string sDepartureDate = "";
                if (registration.DepartureDate != new DateTime()) sDepartureDate = registration.DepartureDate.ToString("dd/MM/yyyy HH:mm:ss");

                string sSituation = "";
                if (registration.Situation == EstacionamentoConsole_Class.Enum.ESituation.Open) sSituation = "1";
                else sSituation = "2";

                using (StreamWriter writer = new(path, append: true))
                {
                    writer.WriteLine(registration.User.Name +"#"+ registration.Vehicle.VehicleType.Description +"#"+ 
                        registration.Vehicle.LicensePlate +"#"+ registration.Vehicle.Description +"#"+ sEntryDate +"#"+ sDepartureDate +"#"+
                            registration.Value.ToString("N2") +"#"+ sSituation);
                }

                result.Success = true;
                result.ResultObject = registration;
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
                List<Registration> lRegistration = [];

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("registration.txt", ""))) Directory.CreateDirectory(path.Replace("registration.txt", ""));
                if (!File.Exists(path)) throw new Exception("Arquivo (registration.txt) não encontrado!!!");

                var lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                    foreach (var line in lines) 
                    { 
                        if (!string.IsNullOrEmpty(line.Trim().ToUpper()))
                        {
                            try
                            {
                                string[] aLine = line.Split('#');
                                if (aLine.Length != 8) throw new Exception("Registro inválido.");

                                Registration registration = new()
                                {
                                    User = new() { Name = aLine[0] },
                                    Vehicle = new()
                                    {
                                        VehicleType = new() { Description = aLine[1] },
                                        LicensePlate = aLine[2],
                                        Description = aLine[3]
                                    },
                                    
                                    EntryDate = Convert.ToDateTime(aLine[4]),
                                    Value = Convert.ToDouble(aLine[6])
                                };

                                if (aLine[5] != "") registration.DepartureDate = Convert.ToDateTime(aLine[5]);

                                if (aLine[7] == "1") registration.Situation = EstacionamentoConsole_Class.Enum.ESituation.Open;
                                else registration.Situation = EstacionamentoConsole_Class.Enum.ESituation.Closed;

                                lRegistration.Add(registration);
                            }
                            catch { }
                        }                            
                    }

                result.Success = true;
                result.ResultObject = lRegistration;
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

        public static Result Update(List<Registration> lRegistration, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("registration.txt", ""))) Directory.CreateDirectory(path.Replace("registration.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    foreach(Registration registration in lRegistration) 
                    { 
                        registration.User ??= new();
                        registration.Vehicle ??= new();
                        registration.Vehicle.VehicleType ??= new();

                        string sEntryDate = "";
                        if (registration.EntryDate != new DateTime()) sEntryDate = registration.EntryDate.ToString("dd/MM/yyyy HH:mm:ss");

                        string sDepartureDate = "";
                        if (registration.DepartureDate != new DateTime()) sDepartureDate = registration.DepartureDate.ToString("dd/MM/yyyy HH:mm:ss");

                        string sSituation = "";
                        if (registration.Situation == EstacionamentoConsole_Class.Enum.ESituation.Open) sSituation = "1";
                        else sSituation = "2";

                        writer.WriteLine(registration.User.Name +"#"+ registration.Vehicle.VehicleType.Description +"#"+ 
                            registration.Vehicle.LicensePlate +"#"+ registration.Vehicle.Description +"#"+ sEntryDate +"#"+ sDepartureDate +"#"+
                                registration.Value.ToString("N2") +"#"+ sSituation);
                    }
                }

                result.Success = true;
                result.ResultObject = lRegistration;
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