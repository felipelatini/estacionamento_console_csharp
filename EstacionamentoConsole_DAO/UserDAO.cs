using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_DAO
{
    public class UserDAO
    {
        public static Result Delete(List<User> lUser, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("user.txt", ""))) Directory.CreateDirectory(path.Replace("user.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { foreach(User user in lUser) { writer.WriteLine(user.Identifier +"#"+ user.Name +"#"+ user.Password ); } }

                result.Success = true;
                result.ResultObject = lUser;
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

        public static Result Insert(User user, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("user.txt", ""))) Directory.CreateDirectory(path.Replace("user.txt", ""));

                using (StreamWriter writer = new(path, append: true)) { writer.WriteLine(user.Identifier +"#"+ user.Name +"#"+ user.Password); }

                result.Success = true;
                result.ResultObject = user;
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

                Cryptography cry = new();
                Result result = new();

                List<User> lUser = [];

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("user.txt", ""))) Directory.CreateDirectory(path.Replace("user.txt", ""));
                if (!File.Exists(path)) throw new Exception("Arquivo (user.txt) não encontrado!!!");

                var lines = File.ReadAllLines(path);
                if (lines.Length > 0)
                    foreach (var line in lines) 
                    { 
                        if (!string.IsNullOrEmpty(line.Trim().ToUpper()))
                        {
                            try
                            {
                                string[] aLine = line.Split("#");
                                if (aLine.Length != 3) throw new Exception("Registro inválido");

                                User user = new()
                                {
                                    Identifier = aLine[0],
                                    Name = aLine[1],
                                    Password = cry.Decrypt(aLine[2])
                                };

                                lUser.Add(user); 
                            }
                            catch { }
                        }
                    }

                result.Success = true;
                result.ResultObject = lUser;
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

        public static Result Update(List<User> lUser, string path)
        { 
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (!Directory.Exists(path.Replace("user.txt", ""))) Directory.CreateDirectory(path.Replace("user.txt", ""));

                using (StreamWriter writer = new(path, append: false)) 
                { foreach(User user in lUser) { writer.WriteLine(user.Identifier +"#"+ user.Name +"#"+ user.Password); } }

                result.Success = true;
                result.ResultObject = lUser;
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
