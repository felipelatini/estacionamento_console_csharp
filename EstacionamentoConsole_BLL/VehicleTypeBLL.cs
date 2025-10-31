using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_DAO;
using EstacionamentoConsole_Framework;

namespace EstacionamentoConsole_BLL
{
    public class VehicleTypeBLL
    {
        public static Result Delete(VehicleType? vehicleType, List<VehicleType>? lVehicleType, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(null, vehicleType, lVehicleType, company, EOperation.Delete);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    vehicleType ??= new();

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "vehicleType.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    lVehicleType ??= [];

                    var veh = lVehicleType.Find(p => p.Description == vehicleType.Description) ?? 
                        throw new Exception("Tipo do veículo não encontrado!!!");

                    lVehicleType.Remove(veh);

                #endregion

                result = VehicleTypeDAO.Delete(lVehicleType, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lVehicleType;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível excluir o tipo do veículo. Motivo: "+ ex.Message;
            }

            return result;
        }

        public static Result Insert(VehicleType? vehicleType, List<VehicleType>? lVehicleType, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(null, vehicleType, lVehicleType, company, EOperation.Insert);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    vehicleType ??= new();

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "vehicleType.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    lVehicleType ??= [];

                    var veh = lVehicleType.Find(p => p.Description == vehicleType.Description);
                    if (veh != null) throw new Exception("Já existe esse tipo do veículo cadastrado!!!");

                #endregion

                result = VehicleTypeDAO.Insert(vehicleType, path);
                if (!result.Success) throw new Exception(result.Error);

                lVehicleType.Add(vehicleType);

                result.Success = true;
                result.ResultObject = lVehicleType;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível inserir o tipo do veículo. Motivo: "+ ex.Message;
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
                List<VehicleType> lVehicleType = [];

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
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "vehicleType.txt");

                #endregion

                #region ..:: Checks the existence of the file ::..

                    bool bGet = true;

                    if (!File.Exists(path))
                    {
                        result = Standard(company, isWindows);
                        if (!result.Success) throw new Exception("Não foi possível criar o arquivo padrão dos tipos dos veículos.");

                        if (result.ResultObject != null) lVehicleType = (List<VehicleType>)result.ResultObject;

                        bGet = false;
                    }

                #endregion

                if (bGet)
                {
                    result = VehicleTypeDAO.Select(path);
                    if (!result.Success) throw new Exception(result.Error);

                    if (result.ResultObject != null) lVehicleType = (List<VehicleType>)result.ResultObject;

                    bool bStandard = false;
                    if (lVehicleType == null) bStandard = true;
                    else if (lVehicleType.Count == 0) bStandard = true;

                    if (bStandard)
                    {
                        result = Standard(company, isWindows);
                        if (!result.Success) throw new Exception("Não foi possível re-criar o arquivo padrão dos tipos dos veículos.");

                        if (result.ResultObject != null) lVehicleType = (List<VehicleType>)result.ResultObject;
                    }
                }

                result.Success = true;
                result.ResultObject = lVehicleType;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível obter os tipos dos veículos. Motivo: " + ex.Message;
            }

            return result;
        }

        public static Result Standard(Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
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
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "vehicleType.txt");

                #endregion


                using (StreamWriter writer = new(path, append: false)) 
                { 
                    writer.WriteLine("CARRO" + "#" + 10);
                    writer.WriteLine("MOTO" + "#" + 10);
                }

                result.Success = true;

                result.ResultObject = new List<VehicleType>() 
                { 
                    new() { Description = "CARRO", NumberParkingSpaces = 1 }, 
                    new() { Description = "MOTO", NumberParkingSpaces = 1 } 
                };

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

        public static Result Update(VehicleType? vehicleTypeOld, VehicleType? vehicleTypeNew, List<VehicleType>? lVehicleType, Company? company, 
            bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(vehicleTypeOld, vehicleTypeNew, lVehicleType, company, EOperation.Update);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    vehicleTypeOld ??= new();
                    vehicleTypeNew ??= new();

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "vehicleType.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    lVehicleType ??= [];

                    var veh = lVehicleType.Find(p => p.Description == vehicleTypeOld.Description) ?? 
                        throw new Exception("Tipo do veículo não encontrado!!!");

                #endregion

                veh.Description = vehicleTypeNew.Description;
                veh.NumberParkingSpaces = vehicleTypeNew.NumberParkingSpaces;

                result = VehicleTypeDAO.Update(lVehicleType, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lVehicleType;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível alterar o tipo do veículo. Motivo: "+ ex.Message;
            }

            return result;
        }

        private static Result Validate(VehicleType? vehicleTypeOld, VehicleType? vehicleTypeNew, List<VehicleType>? lVehicleType, Company? company, 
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

                if (vehicleTypeNew == null) throw new Exception("Tipo do veículo não fornecido.");
                if (lVehicleType == null) throw new Exception("Lista de tipos de veículos não fornecida.");

                if (vehicleTypeNew.Description == null) throw new Exception("Descrição não fornecida.");
                else
                {
                    if (string.IsNullOrEmpty(vehicleTypeNew.Description.Trim())) throw new Exception("Descrição não fornecida.");
                    else vehicleTypeNew.Description = Functions.RemoveSpecialCharacter(vehicleTypeNew.Description.Trim().ToUpper());
                }

                if ((operation == EOperation.Insert) || (operation == EOperation.Update))
                {
                    if (vehicleTypeNew.NumberParkingSpaces == 0) throw new Exception("Número de vagas não fornecido.");
                    else if (vehicleTypeNew.NumberParkingSpaces < 0) throw new Exception("Número de vagas inválido.");

                    if (operation == EOperation.Update)
                    {
                        if (vehicleTypeOld == null) throw new Exception("Tipo do veículo antigo não fornecido.");

                        if (vehicleTypeOld.Description == null) throw new Exception("Descrição antiga não fornecida.");
                        else
                        {
                            if (string.IsNullOrEmpty(vehicleTypeOld.Description.Trim())) throw new Exception("Descrição antiga não fornecida.");
                            else vehicleTypeOld.Description = Functions.RemoveSpecialCharacter(vehicleTypeOld.Description.Trim().ToUpper());
                        }
                    }
                }

                result.Success = true;
                result.ResultObject = vehicleTypeNew;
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