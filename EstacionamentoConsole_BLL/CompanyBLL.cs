using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_DAO;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_BLL
{
    public class CompanyBLL
    {
        public static Result Delete(Company? company, List<Company>? lCompany, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

                string bar;
                if (isWindows) bar = "\\"; else bar = "//";

                string baseDirectory = Directory.GetCurrentDirectory();
                string path = (baseDirectory + bar + "files" + bar + "company.txt");

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), company, lCompany, EOperation.Delete);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                #endregion

                #region ..:: Checks the existence ::..

                    lCompany ??= [];

                    var com = lCompany.Find(p => p.Identifier == company.Identifier) ?? throw new Exception("Empresa não encontrada!!!");

                    lCompany.Remove(com);

                #endregion

                result = CompanyDAO.Delete(lCompany, path);
                if (!result.Success) throw new Exception(result.Error);

                if (Directory.Exists(baseDirectory + bar + "files" + bar + com.Identifier)) 
                    Directory.Delete(baseDirectory + bar + "files" + bar + com.Identifier, true);

                result.Success = true;
                result.ResultObject = lCompany;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível excluir a empresa. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Insert(Company? company, List<Company>? lCompany, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

                string bar;
                if (isWindows) bar = "\\"; else bar = "//";

                string baseDirectory = Directory.GetCurrentDirectory();
                string path = (baseDirectory + bar + "files" + bar + "company.txt");

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), company, lCompany, EOperation.Insert);
                    if (!result.Success) throw new Exception(result.Error);                 

                    company ??= new();

                #endregion

                #region ..:: Checks the existence ::..

                    lCompany ??= [];

                    var com = lCompany.Find(p => p.Identifier == company.Identifier);
                    if (com != null) throw new Exception("Já existe essa empresa cadastrada!!!");

                #endregion

                result = CompanyDAO.Insert(company, path);
                if (!result.Success) throw new Exception(result.Error);

                if (!Directory.Exists(baseDirectory + bar + "files" + bar + company.Identifier)) 
                    Directory.CreateDirectory(baseDirectory + bar + "files" + bar + company.Identifier);

                _ = UserBLL.Insert(new() { Identifier = "00000000000", Name = "ADMINISTRADOR", Password = "123" }, [], company, isWindows);

                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 30, Value = 8.24 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 45, Value = 12.09 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 60, Value = 16.45 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 84, Value = 42.31 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "MOTO" }, Minutes = 15, Value = 3.37 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "MOTO" }, Minutes = 30, Value = 6.65 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "MOTO" }, Minutes = 45, Value = 9.88 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "MOTO" }, Minutes = 60, Value = 12.99 }, [], company, isWindows);
                _ = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "MOTO" }, Minutes = 84, Value = 32.10 }, [], company, isWindows);

                lCompany.Add(company);

                result.Success = true;
                result.ResultObject = lCompany;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível inserir a empresa. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Select(bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

                string bar;
                if (isWindows) bar = "\\"; else bar = "//";

                string baseDirectory = Directory.GetCurrentDirectory();
                string path = (baseDirectory + bar + "files" + bar + "company.txt");

            #endregion

            try
            {
                List<Company> lCompany = [];

                #region ..:: Checks the existence of the file ::..

                    bool bGet = true;

                    if (!File.Exists(path))
                    {
                        result = Standard(isWindows);
                        if (!result.Success) throw new Exception("Não foi possível criar o arquivo padrão da empresa.");

                        if (result.ResultObject != null) lCompany = (List<Company>)result.ResultObject;

                        bGet = false;
                    }

                #endregion

                if (bGet)
                {
                    result = CompanyDAO.Select(path);
                    if (!result.Success) throw new Exception(result.Error);

                    if (result.ResultObject != null) lCompany = (List<Company>)result.ResultObject;

                    bool bStandard = false;
                    if (lCompany == null) bStandard = true;
                    else if (lCompany.Count == 0) bStandard = true;

                    if (bStandard)
                    {
                        result = Standard(isWindows);
                        if (!result.Success) throw new Exception("Não foi possível re-criar o arquivo padrão da empresa.");

                        if (result.ResultObject != null) lCompany = (List<Company>)result.ResultObject;
                    }
                }

                result.Success = true;
                result.ResultObject = lCompany;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível obter as empresas. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Standard(bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

                string bar;
                if (isWindows) bar = "\\"; else bar = "//";

                string baseDirectory = Directory.GetCurrentDirectory();
                string path = (baseDirectory + bar + "files" + bar + "company.txt");

            #endregion

            try
            {
                using (StreamWriter writer = new(path, append: false)) { writer.WriteLine("00000000000000" +"#"+ "ESTACIONAMENTO PARKSYS"); }

                if (!Directory.Exists(baseDirectory + bar + "files" + bar + "00000000000000")) 
                    Directory.CreateDirectory(baseDirectory + bar + "files" + bar + "00000000000000");

                result.Success = true;
                result.ResultObject = new List<Company>() { new() { Identifier = "00000000000000", Name = "ESTACIONAMENTO PARKSYS" } } ;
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

        public static Result Update(Company? companyOld, Company? companyNew, List<Company>? lCompany, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

                string bar;
                if (isWindows) bar = "\\"; else bar = "//";

                string baseDirectory = Directory.GetCurrentDirectory();
                string path = (baseDirectory + bar + "files" + bar + "company.txt");

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(companyOld, companyNew, lCompany, EOperation.Update);
                    if (!result.Success) throw new Exception(result.Error);

                    companyOld ??= new();
                    companyNew ??= new();

                #endregion

                #region ..:: Checks the existence ::..

                    lCompany ??= [];

                    var com = lCompany.Find(p => p.Identifier == companyOld.Identifier) ?? throw new Exception("Empresa não encontrada!!!");

                #endregion

                com.Name = companyNew.Name;

                result = CompanyDAO.Update(lCompany, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lCompany;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível alterar a empresa. Motivo: "+ ex.Message;
            }

            return result;
        }

        private static Result Validate(Company? companyOld, Company? companyNew, List<Company>? lCompany, EOperation operation)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                if (companyNew == null) throw new Exception("Empresa não fornecida.");
                if (lCompany == null) throw new Exception("Lista de empresas não fornecida.");

                if (companyNew.Identifier == null) throw new Exception("CNPJ/CPF não fornecido.");
                else
                {
                    if (string.IsNullOrEmpty(companyNew.Identifier.Trim())) throw new Exception("CNPJ/CPF não fornecido.");
                    else
                    {
                        companyNew.Identifier = Functions.RemoveSpecialCharacter(companyNew.Identifier.Trim().ToUpper());
                        if (!Functions.IsInt(companyNew.Identifier)) throw new Exception("CNPJ/CPF inválido.");

                        if ((companyNew.Identifier.Length != 11) && (companyNew.Identifier.Length != 14)) throw new Exception("CNPJ/CPF inválido.");
                        else
                        {
                            if (companyNew.Identifier.Length == 11)
                                if (!Functions.CPF(companyNew.Identifier)) throw new Exception("CPF inválido.");

                            if (companyNew.Identifier.Length == 14)
                                if (!Functions.CNPJ(companyNew.Identifier)) throw new Exception("CNPJ inválido.");
                        }
                    }
                }

                if (companyNew.Name == null) throw new Exception("Nome não fornecido.");
                else
                {
                    if (string.IsNullOrEmpty(companyNew.Name.Trim())) throw new Exception("Nome não fornecido.");
                    else companyNew.Name = Functions.RemoveSpecialCharacter(companyNew.Name.Trim().ToUpper());
                }

                if ((operation == EOperation.Insert) || (operation == EOperation.Update))
                {
                    if (operation == EOperation.Update)
                    {
                        if (companyOld == null) throw new Exception("Empresa antiga não fornecida.");

                        if (companyOld.Identifier == null) throw new Exception("CNPJ/CPF antigo não fornecido.");
                        else
                        {
                            if (string.IsNullOrEmpty(companyOld.Identifier.Trim())) throw new Exception("CNPJ/CPF antigo não fornecido.");
                            else
                            {
                                companyOld.Identifier = Functions.RemoveSpecialCharacter(companyOld.Identifier.Trim().ToUpper());
                                if (!Functions.IsInt(companyOld.Identifier)) throw new Exception("CNPJ/CPF antigo inválido.");

                                if ((companyOld.Identifier.Length != 11) && (companyOld.Identifier.Length != 14)) 
                                    throw new Exception("CNPJ/CPF antigo inválido.");
                                else
                                {
                                    if (companyOld.Identifier.Length == 11)
                                        if (!Functions.CPF(companyOld.Identifier)) throw new Exception("CPF antigo inválido.");

                                    if (companyOld.Identifier.Length == 14)
                                        if (!Functions.CNPJ(companyOld.Identifier)) throw new Exception("CNPJ antigo inválido.");
                                }
                            }
                        }
                    }
                }

                result.Success = true;
                result.ResultObject = companyNew;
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
