using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_DAO
{
    public class CompanyDAO
    {
        public static Result Delete(List<Company> lCompany, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("company.txt", ""))) Directory.CreateDirectory(path.Replace("company.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { foreach(Company company in lCompany) { writer.WriteLine(company.Identifier + "#" + company.Name); } }

                result.Success = true;
                result.ResultObject = lCompany;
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

        public static Result Insert(Company company, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("company.txt", ""))) Directory.CreateDirectory(path.Replace("company.txt", ""));

                using (StreamWriter writer = new(path, append: true)) { writer.WriteLine(company.Identifier + "#" + company.Name); }

                result.Success = true;
                result.ResultObject = company;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.Error = ex.Message;
            }

            return result;
        }

        public static Result Select(string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();
                List<Company> lCompany = [];

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("company.txt", ""))) Directory.CreateDirectory(path.Replace("company.txt", ""));
                if (!File.Exists(path)) throw new Exception("Arquivo (company.txt) não encontrado!!!");

                var lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                    foreach (var line in lines) 
                    { 
                        if (!string.IsNullOrEmpty(line.Trim().ToUpper()))
                        {
                            try
                            {
                                string[] aLine = line.Split("#");
                                if (aLine.Length != 2) throw new Exception("Registro inválido");

                                Company company = new()
                                {
                                    Identifier = aLine[0],
                                    Name = aLine[1],
                                };

                                lCompany.Add(company); 
                            }
                            catch { }
                        }
                    }

                result.Success = true;
                result.ResultObject = lCompany;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.Error = ex.Message;
            }

            return result;
        }

        public static Result Update(List<Company> lCompany, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("company.txt", ""))) Directory.CreateDirectory(path.Replace("company.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { foreach(Company company in lCompany) { writer.WriteLine(company.Identifier + "#" + company.Name); } }

                result.Success = true;
                result.ResultObject = lCompany;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.Error = ex.Message;
            }

            return result;
        }
    }
}
