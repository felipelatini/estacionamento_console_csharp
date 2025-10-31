using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_DAO
{
    public class PriceTableDAO
    {
        public static Result Delete(List<PriceTable> lPriceTable, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("priceTable.txt", ""))) Directory.CreateDirectory(path.Replace("priceTable.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    foreach(PriceTable priceTable in lPriceTable) 
                    {
                        priceTable.VehicleType ??= new();

                        writer.WriteLine(priceTable.VehicleType.Description +"#"+ priceTable.Minutes +"#"+ priceTable.Value.ToString("N2")); 
                    }
                }

                result.Success = true;
                result.ResultObject = lPriceTable;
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

        public static Result Insert(PriceTable priceTable, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("priceTable.txt", ""))) Directory.CreateDirectory(path.Replace("priceTable.txt", ""));

                priceTable.VehicleType ??= new();

                using (StreamWriter writer = new(path, append: true))
                { writer.WriteLine(priceTable.VehicleType.Description +"#"+ priceTable.Minutes +"#"+ priceTable.Value.ToString("N2")); }

                result.Success = true;
                result.ResultObject = priceTable;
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
                List<PriceTable> lPriceTable = [];

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("priceTable.txt", ""))) Directory.CreateDirectory(path.Replace("priceTable.txt", ""));
                if (!File.Exists(path)) throw new Exception("Arquivo (priceTable.txt) não encontrado!!!");

                var lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                    foreach (var line in lines) 
                    { 
                        if (!string.IsNullOrEmpty(line.Trim().ToUpper()))
                        {
                            try
                            {
                                string[] aLine = line.Split('#');
                                if (aLine.Length != 3) throw new Exception("Tabela de preço inválida.");

                                PriceTable price = new()
                                {
                                    VehicleType = new() { Description = aLine[0] },
                                    Minutes = Convert.ToInt32(aLine[1]),
                                    Value = Convert.ToDouble(aLine[2])
                                };

                                lPriceTable.Add(price);
                            }
                            catch { }
                        }                            
                    }

                result.Success = true;
                result.ResultObject = lPriceTable;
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

        public static Result Update(List<PriceTable> lPriceTable, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("priceTable.txt", ""))) Directory.CreateDirectory(path.Replace("priceTable.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    foreach(PriceTable priceTable in lPriceTable) 
                    { 
                        priceTable.VehicleType ??= new();

                        writer.WriteLine(priceTable.VehicleType.Description +"#"+ priceTable.Minutes +"#"+ priceTable.Value.ToString("N2"));
                    }
                }

                result.Success = true;
                result.ResultObject = lPriceTable;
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
