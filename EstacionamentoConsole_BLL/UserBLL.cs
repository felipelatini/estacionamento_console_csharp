using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_DAO;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_BLL
{
    public class UserBLL
    {
        public static Result Delete(User? users, List<User>? lUser, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), users, lUser, company, EOperation.Delete);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    users ??= new();

                    lUser ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "user.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    var use = lUser.Find(p => p.Identifier == users.Identifier) ?? throw new Exception("Usuário não encontrado!!!");
                    lUser.Remove(use);

                #endregion

                result = UserDAO.Delete(lUser, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lUser;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível excluir o usuário. Motivo: " + ex.Message;
            }

            return result;
        }

        public static Result Insert(User? users, List<User>? lUser, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Cryptography cry = new();
                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), users, lUser, company, EOperation.Insert);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();
                    users ??= new();

                    lUser ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "user.txt");

                #endregion
                
                if (users.Password != null) users.Password = cry.Encrypt(users.Password);

                #region ..:: Checks the existence ::..

                    var use = lUser.Find(p => p.Identifier == users.Identifier);
                    if (use != null) throw new Exception("Já existe esse usuário cadastrado!!!");

                #endregion

                result = UserDAO.Insert(users, path);
                if (!result.Success) throw new Exception(result.Error);

                if (users.Password != null) users.Password = cry.Decrypt(users.Password);

                lUser.Add(users);

                result.Success = true;
                result.ResultObject = lUser;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível inserir o usuário. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Select(Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..
                
                Result result = new();

            #endregion

            try
            {
                List<User> lUser = [];

                #region ..:: Validation ::..

                    if (company == null) throw new Exception("Empresa não fornecida.");

                    if (string.IsNullOrEmpty(company.Identifier)) throw new Exception("CNPJ/CPF da empresa não fornecido.");
                    else
                    {
                        company.Identifier = Functions.RemoveSpecialCharacter(company.Identifier.Trim().ToUpper());
                        if (!Functions.IsInt(company.Identifier)) throw new Exception("CNPJ/CPF da empresa inválido.");

                        if ((company.Identifier.Length != 11) && (company.Identifier.Length != 14)) throw new Exception("CNPJ/CPF da empresa inválido.");
                        else
                        {
                            if (company.Identifier.Length == 11)
                                if (!Functions.CPF(company.Identifier)) throw new Exception("CPF da empresa inválido.");

                            if (company.Identifier.Length == 14)
                                if (!Functions.CNPJ(company.Identifier)) throw new Exception("CNPJ da empresa inválido.");
                        }
                    }

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "user.txt");

                #endregion

                #region ..:: Checks the existence of the file ::..

                    bool bGet = true;

                    if (!File.Exists(path))
                    {
                        result = Standard(company, isWindows);

                        if (!result.Success) throw new Exception("Não foi possível criar o arquivo padrão do usuário.");
                        if (result.ResultObject != null) lUser = (List<User>)result.ResultObject;

                        bGet = false;
                    }

                #endregion

                if (bGet)
                {
                    result = UserDAO.Select(path);
                    if (!result.Success) throw new Exception(result.Error);

                    if (result.ResultObject != null) lUser = (List<User>)result.ResultObject;

                    bool bStandard = false;
                    if (lUser == null) bStandard = true;
                    else if (lUser.Count == 0) bStandard = true;

                    if (bStandard)
                    {
                        result = Standard(company, isWindows);

                        if (!result.Success) throw new Exception("Não foi possível re-criar o arquivo padrão do usuário.");
                        if (result.ResultObject != null) lUser = (List<User>)result.ResultObject;
                    }
                }

                result.Success = true;
                result.ResultObject = lUser;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível obter os usuários. Motivo: " + ex.Message;
            }

            return result;
        }

        public static Result Standard(Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Cryptography cry = new();
                Result result = new();

            #endregion

            try
            {
                List<User> lstUser = [];

                #region ..:: Validation ::..

                    if (company == null) throw new Exception("Empresa não fornecida.");

                    if (string.IsNullOrEmpty(company.Identifier)) throw new Exception("CNPJ/CPF da empresa não fornecido.");
                    else
                    {
                        company.Identifier = Functions.RemoveSpecialCharacter(company.Identifier.Trim().ToUpper());
                        if (!Functions.IsInt(company.Identifier)) throw new Exception("CNPJ/CPF da empresa inválido.");

                        if ((company.Identifier.Length != 11) && (company.Identifier.Length != 14)) throw new Exception("CNPJ/CPF da empresa inválido.");
                        else
                        {
                            if (company.Identifier.Length == 11)
                                if (!Functions.CPF(company.Identifier)) throw new Exception("CPF da empresa inválido.");

                            if (company.Identifier.Length == 14)
                                if (!Functions.CNPJ(company.Identifier)) throw new Exception("CNPJ da empresa inválido.");
                        }
                    }

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "user.txt");

                #endregion

                using (StreamWriter writer = new(path, append: false)) { writer.WriteLine("00000000000" +"#"+ "ADMINISTRADOR" +"#"+ cry.Encrypt("123")); }

                lstUser.Add(new() { Identifier = "00000000000", Name = "ADMINISTRADOR", Password = "123" });

                result.Success = true;
                result.ResultObject = lstUser;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = true;
                result.ResultObject = null;
                result.Error = ex.Message;
            }

            return result;
        }

        public static Result Update(User? userOld, User? userNew, List<User>? lUser, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Cryptography cry = new();
                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(userOld, userNew, lUser, company, EOperation.Update);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    userOld ??= new();
                    userNew ??= new();

                    lUser ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "user.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    var use = lUser.Find(p => p.Identifier == userOld.Identifier) ?? throw new Exception("Usuário não encontrado!!!");

                #endregion

                use.Name = userNew.Name;

                if (userNew.Password != null) use.Password = cry.Encrypt(userNew.Password);

                result = UserDAO.Update(lUser, path);
                if (!result.Success) throw new Exception(result.Error);

                if (use.Password != null) use.Password = cry.Decrypt(use.Password);

                result.Success = true;
                result.ResultObject = lUser;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível alterar o usuário. Motivo: "+ ex.Message;
            }

            return result;
        }

        private static Result Validate(User? userOld, User? userNew, List<User>? lUser, Company? company, EOperation operation)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (company == null) throw new Exception("Empresa não fornecida.");

                if (string.IsNullOrEmpty(company.Identifier)) throw new Exception("CNPJ/CPF da empresa não fornecido.");
                else
                {
                    company.Identifier = Functions.RemoveSpecialCharacter(company.Identifier.Trim().ToUpper());
                    if (!Functions.IsInt(company.Identifier)) throw new Exception("CNPJ/CPF da empresa inválido.");

                    if ((company.Identifier.Length != 11) && (company.Identifier.Length != 14)) throw new Exception("CNPJ/CPF da empresa inválido.");
                    else
                    {
                        if (company.Identifier.Length == 11)
                            if (!Functions.CPF(company.Identifier)) throw new Exception("CPF da empresa inválido.");

                        if (company.Identifier.Length == 14)
                            if (!Functions.CNPJ(company.Identifier)) throw new Exception("CNPJ da empresa inválido.");
                    }
                }

                if (userNew == null) throw new Exception("Usuário não fornecido.");
                if (lUser == null) throw new Exception("Lista de usuários não fornecida.");

                if (userNew.Identifier == null) throw new Exception("CPF não fornecido.");
                else
                {
                    if (string.IsNullOrEmpty(userNew.Identifier.Trim())) throw new Exception("CPF não fornecido.");
                    else
                    {
                        userNew.Identifier = Functions.RemoveSpecialCharacter(userNew.Identifier.Trim().ToUpper());
                        if (!Functions.IsInt(userNew.Identifier)) throw new Exception("CPF inválido.");

                        if (userNew.Identifier.Length != 11) throw new Exception("CPF inválido.");
                        else if (!Functions.CPF(userNew.Identifier)) throw new Exception("CPF inválido.");
                    }
                }

                if ((operation == EOperation.Insert) || (operation == EOperation.Update))
                {
                    if (userNew.Name == null) throw new Exception("Nome não fornecido.");
                    else
                    {
                        if (string.IsNullOrEmpty(userNew.Name.Trim())) throw new Exception("Nome não fornecido.");
                        else userNew.Name = Functions.RemoveSpecialCharacter(userNew.Name.Trim().ToUpper());
                    }

                    if (userNew.Password == null) throw new Exception("Senha não fornecida.");
                    else
                    {
                        if (string.IsNullOrEmpty(userNew.Password.Trim())) throw new Exception("Senha não fornecida.");
                        else userNew.Password = userNew.Password.Trim();
                    }

                    if (operation == EOperation.Update)
                    {
                        if (userOld == null) throw new Exception("Usuário antigo não fornecido.");

                        if (userOld.Identifier == null) throw new Exception("CPF antigo não fornecido.");
                        else
                        {
                            if (string.IsNullOrEmpty(userOld.Identifier.Trim())) throw new Exception("CPF antigo não fornecido.");
                            else
                            {
                                userOld.Identifier = Functions.RemoveSpecialCharacter(userOld.Identifier.Trim().ToUpper());
                                if (!Functions.IsInt(userOld.Identifier)) throw new Exception("CPF antigo inválido.");

                                if (userOld.Identifier.Length != 11) throw new Exception("CPF antigo inválido.");
                                else if (!Functions.CPF(userOld.Identifier)) throw new Exception("CPF antigo inválido.");
                            }
                        }
                    }
                }

                result.Success = true;
                result.ResultObject = userNew;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = ex.Message;
            }

            return result;
        }
    }
}
