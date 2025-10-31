using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_DAO;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_BLL
{
    public class MonthlyPayerBLL
    {
        public static Result Insert(MonthlyPayer? monthlyPayer, List<MonthlyPayer>? lMonthlyPayer, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                

                #region ..:: Validation ::..

                    result = Validate(null, monthlyPayer, lMonthlyPayer, company, EOperation.Insert);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    monthlyPayer ??= new();
                    monthlyPayer.Vehicle ??= new();

                    lMonthlyPayer ??= [];                    

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    if (lMonthlyPayer.Count > 0)
                    {
                        foreach(MonthlyPayer mo in lMonthlyPayer) { mo.Vehicle ??= new(); };

                        #pragma warning disable CS8602
                        var mon = lMonthlyPayer.Find(p => p.Vehicle.LicensePlate == monthlyPayer.Vehicle.LicensePlate);
                        #pragma warning restore CS8602

                        if (mon != null) throw new Exception("Já existe esse mensalista cadastrado!!!");
                    }

                #endregion

                result = MonthlyPayerDAO.Insert(monthlyPayer, path);
                if (!result.Success) throw new Exception(result.Error);

                lMonthlyPayer.Add(monthlyPayer);

                result.Success = true;
                result.ResultObject = lMonthlyPayer;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível inserir o mensalista. Motivo: "+ ex.Message;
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
                List<MonthlyPayer> lMonthlyPayer = [];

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
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                #endregion

                #region ..:: Checks the existence of the file ::..

                    bool bGet = true;

                    if (!File.Exists(path))
                    {
                        using (File.Create(path)) { }
                        bGet = false;
                    }

                #endregion

                if (bGet)
                {
                    result = MonthlyPayerDAO.Select(path);
                    if (!result.Success) throw new Exception(result.Error);

                    if (result.ResultObject != null) lMonthlyPayer = (List<MonthlyPayer>)result.ResultObject;
                }

                result.Success = true;
                result.ResultObject = lMonthlyPayer;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível obter os mensalistas. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Update(MonthlyPayer? monthlyPayerOld, MonthlyPayer? monthlyPayerNew, List<MonthlyPayer>? lMonthlyPayer, Company? company, 
            bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(monthlyPayerOld, monthlyPayerNew, lMonthlyPayer, company, EOperation.Update);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    monthlyPayerOld ??= new();
                    monthlyPayerOld.Vehicle ??= new();

                    monthlyPayerNew ??= new();

                    lMonthlyPayer ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "monthlyPayer.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    if (lMonthlyPayer.Count > 0)
                    {
                        foreach(MonthlyPayer mo in lMonthlyPayer) { mo.Vehicle ??= new(); };

                        #pragma warning disable CS8602
                        var mon = lMonthlyPayer.Find(p => p.Vehicle.LicensePlate == monthlyPayerOld.Vehicle.LicensePlate) ?? 
                            throw new Exception("Mensalista não encontrado!!!");
                        #pragma warning restore CS8602

                        mon.Name = monthlyPayerNew.Name;
                        mon.EndDate = monthlyPayerNew.EndDate;
                        mon.Value = monthlyPayerNew.Value;
                    }

                #endregion

                result = MonthlyPayerDAO.Update(lMonthlyPayer, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lMonthlyPayer;
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível alterar o mensalista. Motivo: "+ ex.Message;
            }

            return result;
        }

        private static Result Validate(MonthlyPayer? monthlyPayerOld, MonthlyPayer? monthlyPayerNew, List<MonthlyPayer>? lMonthlyPayer, Company? company,
            EOperation operation)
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

                if (monthlyPayerNew == null) throw new Exception("Mensalista não fornecido.");
                if (lMonthlyPayer == null) throw new Exception("Lista de mensalistas não fornecida.");

                if (monthlyPayerNew.Vehicle == null) throw new Exception("Veículo não fornecido.");
                else
                {
                    if (monthlyPayerNew.Vehicle.LicensePlate == null) throw new Exception("Placa do veículo não fornecida.");
                    else
                    {
                        if (string.IsNullOrEmpty(monthlyPayerNew.Vehicle.LicensePlate.Trim())) throw new Exception("Placa do veículo não fornecida.");
                        else monthlyPayerNew.Vehicle.LicensePlate = Functions.RemoveSpecialCharacter(monthlyPayerNew.Vehicle.LicensePlate.ToUpper());
                    }
                }

                if ((operation == EOperation.Insert) || (operation == EOperation.Update))
                {
                    if (monthlyPayerNew.Vehicle.VehicleType == null) throw new Exception("Tipo do veículo não fornecido.");
                    else
                    {
                        if (monthlyPayerNew.Vehicle.VehicleType.Description == null) throw new Exception("Descrição do tipo do veículo não fornecida.");
                        else
                        {
                            if (string.IsNullOrEmpty(monthlyPayerNew.Vehicle.VehicleType.Description.Trim())) 
                                throw new Exception("Descrição do tipo do veículo não fornecida.");
                            else 
                                monthlyPayerNew.Vehicle.VehicleType.Description = 
                                    Functions.RemoveSpecialCharacter(monthlyPayerNew.Vehicle.VehicleType.Description.ToUpper());
                        }
                    }

                    if (monthlyPayerNew.Vehicle.Description == null) throw new Exception("Descrição do veículo não fornecida.");
                    else
                    {
                        if (string.IsNullOrEmpty(monthlyPayerNew.Vehicle.Description.Trim())) throw new Exception("Descrição do veículo não fornecida.");
                        else monthlyPayerNew.Vehicle.Description = Functions.RemoveSpecialCharacter(monthlyPayerNew.Vehicle.Description.ToUpper());
                    }

                    if (monthlyPayerNew.Name == null) throw new Exception("Nome do cliente não fornecido.");
                    else
                    {
                        if (string.IsNullOrEmpty(monthlyPayerNew.Name.Trim())) throw new Exception("Nome do cliente não fornecido.");
                        else monthlyPayerNew.Name = Functions.RemoveSpecialCharacter(monthlyPayerNew.Name.Trim().ToUpper());
                    }

                    if (monthlyPayerNew.EndDate == new DateTime()) throw new Exception("Data limite não fornecida.");
                    else
                    {
                        monthlyPayerNew.EndDate = Convert.ToDateTime(monthlyPayerNew.EndDate.ToString("dd/MM/yyyy"));

                        if (monthlyPayerNew.EndDate < Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"))) 
                            throw new Exception("Data limite inválida. (Maior ou igual a hoje)");
                    }                        

                    if (monthlyPayerNew.Value == 0) throw new Exception("Valor não fornecido.");
                    else if (monthlyPayerNew.Value <= 0) throw new Exception("Valor inválido.");

                    if (operation == EOperation.Update)
                    {
                        if (monthlyPayerOld == null) throw new Exception("Mensalista antigo não fornecido.");

                        if (monthlyPayerOld.Vehicle == null) throw new Exception("Veículo antigo não fornecido.");
                        else
                        {
                            if (monthlyPayerOld.Vehicle.LicensePlate == null) throw new Exception("Placa do veículo antigo não fornecida.");
                            else
                            {
                                if (string.IsNullOrEmpty(monthlyPayerOld.Vehicle.LicensePlate.Trim())) 
                                    throw new Exception("Placa do veículo antigo não fornecida.");
                                else 
                                    monthlyPayerOld.Vehicle.LicensePlate = 
                                        Functions.RemoveSpecialCharacter(monthlyPayerOld.Vehicle.LicensePlate.ToUpper());
                            }
                        }
                    }
                }

                result.Success = true;
                result.ResultObject = monthlyPayerNew;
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