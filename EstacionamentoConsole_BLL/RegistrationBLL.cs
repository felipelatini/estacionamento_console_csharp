using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_DAO;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_BLL
{
    public class RegistrationBLL
    {
        public static Result CalculateValue(Registration? registration, List<PriceTable> lPriceTable)
        {
            #region ..:: Declaration ::..

                Result result = new();

                double dValue = 0;
                DateTime dtClosingDate = DateTime.Now;

            #endregion

            try
            {
                #region ..:: Validation ::..

                    registration ??= new();

                    if (registration.Vehicle == null) throw new Exception("Veículo não fornecido.");
                    else
                    {
                        if (registration.Vehicle.LicensePlate == null) throw new Exception("Placa do veículo não fornecida.");
                        else
                        {
                            if (string.IsNullOrEmpty(registration.Vehicle.LicensePlate.Trim())) throw new Exception("Placa do veículo não fornecida.");
                            else registration.Vehicle.LicensePlate = Functions.RemoveSpecialCharacter(registration.Vehicle.LicensePlate.ToUpper());
                        }
                    }

                    if (registration.EntryDate == new DateTime()) throw new Exception("Data da entrada não fornecida.");
                    else registration.EntryDate = Convert.ToDateTime(registration.EntryDate.ToString("dd/MM/yyyy HH:mm:ss"));

                #endregion

                List<PriceTable> lPriceTableVehicleType =
                    lPriceTable.Where(x => x.VehicleType.Description == registration.Vehicle.VehicleType.Description).ToList();

                List<PriceTable> lPriceDesccending = [.. lPriceTableVehicleType.OrderByDescending(p => p.Minutes)];

                TimeSpan tLengthStay = dtClosingDate - registration.EntryDate;
                double iMinutes = Convert.ToDouble(tLengthStay.TotalMinutes.ToString("N2"));

                double dCount = iMinutes;
                while(dCount > 0)
                {
                    int iCountPrice = 1;

                    foreach (PriceTable pri in lPriceDesccending)
                    {
                        if (dCount >= pri.Minutes)
                        {
                            dValue += pri.Value;
                            dCount -= pri.Minutes;
                            break;
                        }
                        
                        if (lPriceDesccending.Count == iCountPrice)
                        {
                            dValue += pri.Value;
                            dCount = 0;
                        }

                        iCountPrice++;
                    }
                }

                result.Success = true;
                result.ResultObject = dtClosingDate.ToString("dd/MM/yyyy HH:mm:ss") + "#" + dValue.ToString("N2");
                result.Error = null;
            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível calcular o valor. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Insert(Registration? registration, List<Registration>? lRegistration, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), registration, lRegistration, company, EOperation.Insert);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    registration ??= new();
                    registration.User ??= new();
                    registration.Vehicle ??= new();
                    registration.Vehicle.VehicleType ??= new();

                    lRegistration ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                #endregion
                
                #region ..:: Checks the existence ::..

                    if (lRegistration.Count > 0)
                    {
                        foreach(Registration pr in lRegistration) 
                        {
                            pr.User ??= new();
                            pr.Vehicle ??= new();
                            pr.Vehicle.VehicleType ??= new();
                        };

                        #pragma warning disable CS8602
                        var reg = lRegistration.Find(p => p.Vehicle.LicensePlate == registration.Vehicle.LicensePlate && 
                            p.Situation == EstacionamentoConsole_Class.Enum.ESituation.Open);
                        #pragma warning restore CS8602

                        if (reg != null) throw new Exception("Já existe um veículo estacionado com essa placa!!!");
                    }

                #endregion

                result = RegistrationDAO.Insert(registration, path);
                if (!result.Success) throw new Exception(result.Error);

                lRegistration.Add(registration);

                result.Success = true;
                result.ResultObject = lRegistration;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível inserir o registro. Motivo: "+ ex.Message;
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
                List<Registration> lRegistration = [];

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
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                #endregion

                bool bGet = true;

                if (!File.Exists(path))
                {
                    using (File.Create(path)) { }
                    bGet = false;
                }

                if (bGet)
                {
                    result = RegistrationDAO.Select(path);
                    if (!result.Success) throw new Exception(result.Error);

                    if (result.ResultObject != null) lRegistration = (List<Registration>)result.ResultObject;
                }

                result.Success = true;
                result.ResultObject = lRegistration;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível obter os registros. Motivo: " + ex.Message;
            }

            return result;
        }

        public static Result Update(Registration? registrationOld, Registration? registrationNew, List<Registration>? lRegistration, Company? company, 
            bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(registrationOld, registrationNew, lRegistration, company, EOperation.Update);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    registrationOld ??= new();
                    registrationOld.User ??= new();
                    registrationOld.Vehicle ??= new();
                    registrationOld.Vehicle.VehicleType ??= new();

                    registrationNew ??= new();

                    lRegistration ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "registration.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    if (lRegistration.Count > 0)
                    {
                        foreach(Registration re in lRegistration) 
                        {
                            re.User ??= new();
                            re.Vehicle ??= new();
                            re.Vehicle.VehicleType ??= new();
                        };

                        #pragma warning disable CS8602
                        var reg = lRegistration.Find(p => p.Vehicle.LicensePlate == registrationOld.Vehicle.LicensePlate && 
                            p.Situation == EstacionamentoConsole_Class.Enum.ESituation.Open) ?? throw new Exception("Registro não encontrado!!!");
                        #pragma warning restore CS8602

                        reg.DepartureDate = registrationNew.DepartureDate;
                        reg.Value = registrationNew.Value;
                        reg.Situation = registrationNew.Situation;
                    }

                #endregion               

                result = RegistrationDAO.Update(lRegistration, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lRegistration;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível alterar o registro. Motivo: "+ ex.Message;
            }

            return result;
        }

        private static Result Validate(Registration? registrationOld, Registration? registrationNew, List<Registration>? lRegistration, Company? company,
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

                if (registrationNew == null) throw new Exception("Registro não fornecido.");
                if (lRegistration == null) throw new Exception("Lista de registros não fornecida.");

                if (registrationNew.Vehicle == null) throw new Exception("Veículo não fornecido.");
                else
                {
                    if (registrationNew.Vehicle.LicensePlate == null) throw new Exception("Placa do veículo não fornecida.");
                    else
                    {
                        if (string.IsNullOrEmpty(registrationNew.Vehicle.LicensePlate.Trim())) throw new Exception("Placa do veículo não fornecida.");
                        else registrationNew.Vehicle.LicensePlate = Functions.RemoveSpecialCharacter(registrationNew.Vehicle.LicensePlate.ToUpper());
                    }
                }

                if ((operation == EOperation.Insert) || (operation == EOperation.Update))
                {
                    if (registrationNew.User == null) throw new Exception("Usuário não fornecido.");
                    else
                    {
                        if (registrationNew.User.Name == null) throw new Exception("Nome do usuário não fornecido.");
                        else
                        {
                            if (string.IsNullOrEmpty(registrationNew.User.Name.Trim())) throw new Exception("Nome do usuário não fornecido.");
                            else registrationNew.User.Name = Functions.RemoveSpecialCharacter(registrationNew.User.Name.Trim().ToUpper());
                        }
                    }

                    if (registrationNew.Vehicle.VehicleType == null) throw new Exception("Tipo do veículo não fornecido.");
                    else
                    {
                        if (registrationNew.Vehicle.VehicleType.Description == null) throw new Exception("Descrição do tipo do veículo não fornecida.");
                        else
                        {
                            if (string.IsNullOrEmpty(registrationNew.Vehicle.VehicleType.Description.Trim())) 
                                throw new Exception("Descrição do tipo do veículo não fornecida.");
                            else
                                registrationNew.Vehicle.VehicleType.Description = 
                                    Functions.RemoveSpecialCharacter(registrationNew.Vehicle.VehicleType.Description.ToUpper());
                        }
                    }

                    if (registrationNew.Vehicle.Description == null) throw new Exception("Descrição do veículo não fornecida.");
                    else
                    {
                        if (string.IsNullOrEmpty(registrationNew.Vehicle.Description.Trim())) throw new Exception("Descrição do veículo não fornecida.");
                        else registrationNew.Vehicle.Description = Functions.RemoveSpecialCharacter(registrationNew.Vehicle.Description.ToUpper());
                    }

                    if (registrationNew.EntryDate == new DateTime()) throw new Exception("Data da entrada não fornecida.");
                    else
                    {
                        if (registrationNew.Situation == ESituation.Open)
                        {
                            if (registrationNew.EntryDate.ToString("dd/MM/yyyy") != DateTime.Now.ToString("dd/MM/yyyy"))
                                throw new Exception("Data de entrada não pode ser diferente que a atual.");
                        }

                        registrationNew.EntryDate = Convert.ToDateTime(registrationNew.EntryDate.ToString("dd/MM/yyyy HH:mm:ss"));
                    }

                    if (operation == EOperation.Insert)
                    {
                        registrationNew.DepartureDate = new DateTime();
                        registrationNew.Value = 0;
                        registrationNew.Situation = ESituation.Open;
                    }
                    else
                    {
                        if (registrationOld == null) throw new Exception("Registro antigo não fornecido.");

                        if (registrationOld.Vehicle == null) throw new Exception("Veículo antigo não fornecido.");
                        else
                        {
                            if (registrationOld.Vehicle.LicensePlate == null) throw new Exception("Placa do veículo antigo não fornecida.");
                            else
                            {
                                if (string.IsNullOrEmpty(registrationOld.Vehicle.LicensePlate.Trim())) 
                                    throw new Exception("Placa do veículo antigo não fornecida.");
                                else 
                                    registrationOld.Vehicle.LicensePlate = 
                                        Functions.RemoveSpecialCharacter(registrationOld.Vehicle.LicensePlate.ToUpper());
                            }
                        }

                        if (registrationNew.DepartureDate > DateTime.Now) throw new Exception("Data de saída não pode ser maior que a atual.");
                        else registrationNew.DepartureDate = Convert.ToDateTime(registrationNew.DepartureDate.ToString("dd/MM/yyyy HH:mm:ss"));

                        if (!registrationNew.bMonthlyPayer)
                        {
                            if (registrationNew.Value == 0) throw new Exception("Valor não fornecido.");
                            else if (registrationNew.Value <= 0) throw new Exception("Valor inválido.");
                        }

                        registrationNew.Situation = ESituation.Closed;
                    }
                }
                else
                {
                    if (registrationNew.EntryDate == new DateTime()) 
                        throw new Exception("Data da entrada não fornecida.");
                }

                result.Success = true;
                result.ResultObject = registrationNew;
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