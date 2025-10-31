using EstacionamentoConsole_Class;
using EstacionamentoConsole_Class.Enum;
using EstacionamentoConsole_DAO;
using EstacionamentoConsole_Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstacionamentoConsole_BLL
{
    public class PriceTableBLL
    {
        public static Result Delete(PriceTable? priceTable, List<PriceTable>? lPriceTable, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), priceTable, lPriceTable, company, EOperation.Delete);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    priceTable ??= new();
                    priceTable.VehicleType ??= new();

                    lPriceTable ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "priceTable.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    if (lPriceTable.Count > 0)
                    {
                        foreach(PriceTable pr in lPriceTable) { pr.VehicleType ??= new(); };

                        #pragma warning disable CS8602
                        var pri = lPriceTable.Find(p => p.VehicleType.Description == priceTable.VehicleType.Description && 
                            p.Minutes == priceTable.Minutes) ?? throw new Exception("Tabela de preço não encontrada!!!");
                        #pragma warning restore CS8602

                        lPriceTable.Remove(pri);
                    }

                #endregion

                result = PriceTableDAO.Delete(lPriceTable, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lPriceTable;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível excluir a tabela de preço. Motivo: " + ex.Message;
            }

            return result;
        }

        public static Result Insert(PriceTable? priceTable, List<PriceTable>? lPriceTable, Company? company, bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(new(), priceTable, lPriceTable, company, EOperation.Insert);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    priceTable ??= new();
                    priceTable.VehicleType ??= new();

                    lPriceTable ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "priceTable.txt");

                #endregion
                
                #region ..:: Checks the existence ::..

                    if (lPriceTable.Count > 0)
                    {
                        foreach(PriceTable pr in lPriceTable) { pr.VehicleType ??= new(); };

                        #pragma warning disable CS8602
                        var pri = lPriceTable.Find(p => p.VehicleType.Description == priceTable.VehicleType.Description && 
                            p.Minutes == priceTable.Minutes);
                        #pragma warning restore CS8602

                        if (pri != null) throw new Exception("Já existe essa tabela de preço cadastrada!!!");
                    }

                #endregion

                result = PriceTableDAO.Insert(priceTable, path);
                if (!result.Success) throw new Exception(result.Error);

                lPriceTable.Add(priceTable);

                result.Success = true;
                result.ResultObject = lPriceTable;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível inserir a tabela de preço. Motivo: "+ ex.Message;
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
                List<PriceTable> lPriceTable = [];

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
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "priceTable.txt");

                #endregion

                #region ..:: Checks the existence of the file ::..

                    bool bGet = true;

                    if (!File.Exists(path))
                    {
                        result = Standard(company, isWindows);

                        if (!result.Success) throw new Exception("Não foi possível criar o arquivo padrão da tabela de preço.");
                        if (result.ResultObject != null) lPriceTable = (List<PriceTable>)result.ResultObject;

                        bGet = false;
                    }

                #endregion

                if (bGet)
                {
                    result = PriceTableDAO.Select(path);
                    if (!result.Success) throw new Exception(result.Error);

                    if (result.ResultObject != null) lPriceTable = (List<PriceTable>)result.ResultObject;

                    bool bStandard = false;
                    if (lPriceTable == null) bStandard = true;
                    else if (lPriceTable.Count == 0) bStandard = true;

                    if (bStandard)
                    {
                        result = Standard(company, isWindows);

                        if (!result.Success) throw new Exception("Não foi possível re-criar o arquivo padrão da tabela de preço.");
                        if (result.ResultObject != null) lPriceTable = (List<PriceTable>)result.ResultObject;
                    }
                }

                result.Success = true;
                result.ResultObject = lPriceTable;
                result.Error = null;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível obter os tabelas de preços. Motivo: " + ex.Message;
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
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "priceTable.txt");

                #endregion

                using (StreamWriter writer = new(path, append: false)) 
                { 
                    writer.WriteLine("CARRO" + "#15#4,19");
                    writer.WriteLine("CARRO" + "#30#8,24");
                    writer.WriteLine("CARRO" + "#45#12,09");
                    writer.WriteLine("CARRO" + "#60#16,45");
                    writer.WriteLine("CARRO" + "#84#42,31");
                    writer.WriteLine("MOTO" + "#15#3,37");
                    writer.WriteLine("MOTO" + "#30#6,65");
                    writer.WriteLine("MOTO" + "#45#9,88");
                    writer.WriteLine("MOTO" + "#60#12,99");
                    writer.WriteLine("MOTO" + "#84#32,10");
                }

                result.Success = true;

                result.ResultObject = new List<PriceTable>()
                { 
                    new() { VehicleType = new() { Description = "CARRO" }, Minutes = 15, Value = 4.19 },
                    new() { VehicleType = new() { Description = "CARRO" }, Minutes = 30, Value = 8.24 },
                    new() { VehicleType = new() { Description = "CARRO" }, Minutes = 45, Value = 12.09 },
                    new() { VehicleType = new() { Description = "CARRO" }, Minutes = 60, Value = 16.45 },
                    new() { VehicleType = new() { Description = "CARRO" }, Minutes = 84, Value = 42.31 },
                    new() { VehicleType = new() { Description = "MOTO" }, Minutes = 15, Value = 3.37 },
                    new() { VehicleType = new() { Description = "MOTO" }, Minutes = 30, Value = 6.65 },
                    new() { VehicleType = new() { Description = "MOTO" }, Minutes = 45, Value = 9.88 },
                    new() { VehicleType = new() { Description = "MOTO" }, Minutes = 60, Value = 12.99 },
                    new() { VehicleType = new() { Description = "MOTO" }, Minutes = 84, Value = 32.10 }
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

        public static Result Update(PriceTable? priceTableOld, PriceTable? priceTableNew, List<PriceTable>? lPriceTable, Company? company, 
            bool isWindows)
        {
            #region ..:: Declaration ::..

                Result result = new();

            #endregion

            try
            {
                #region ..:: Validation ::..

                    result = Validate(priceTableOld, priceTableNew, lPriceTable, company, EOperation.Update);
                    if (!result.Success) throw new Exception(result.Error);

                    company ??= new();

                    priceTableOld ??= new();                    
                    priceTableOld.VehicleType ??= new();

                    priceTableNew ??= new();

                    lPriceTable ??= [];

                    string bar;
                    if (isWindows) bar = "\\"; else bar = "//";

                    string baseDirectory = Directory.GetCurrentDirectory();
                    string path = (baseDirectory + bar + "files" + bar + company.Identifier + bar + "priceTable.txt");

                #endregion

                #region ..:: Checks the existence ::..

                    if (lPriceTable.Count > 0)
                    {
                        foreach(PriceTable pr in lPriceTable) { pr.VehicleType ??= new(); };

                        #pragma warning disable CS8602
                        var pri = lPriceTable.Find(p => p.VehicleType.Description == priceTableOld.VehicleType.Description && 
                            p.Minutes == priceTableOld.Minutes) ?? throw new Exception("Tabela de preço não encontrada!!!");
                        #pragma warning restore CS8602

                        pri.Value = priceTableNew.Value;
                    }

                #endregion               

                result = PriceTableDAO.Update(lPriceTable, path);
                if (!result.Success) throw new Exception(result.Error);

                result.Success = true;
                result.ResultObject = lPriceTable;
                result.Error = null;

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.ResultObject = null;
                result.Error = "Não foi possível alterar a tabela de preço. Motivo: "+ ex.Message;
            }

            return result;
        }

        private static Result Validate(PriceTable? priceTableOld, PriceTable? priceTableNew, List<PriceTable>? lPriceTable, Company? company, 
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

                if (priceTableNew == null) throw new Exception("Tabela de preço não fornecida.");
                if (lPriceTable == null) throw new Exception("Lista de tabelas de preços não fornecida.");

                if (priceTableNew.VehicleType == null) throw new Exception("Tipo do veículo não fornecido.");
                else
                {
                    if (priceTableNew.VehicleType.Description == null) throw new Exception("Descrição do tipo do veículo não fornecida.");
                    else
                    {
                        if (string.IsNullOrEmpty(priceTableNew.VehicleType.Description.Trim())) 
                            throw new Exception("Descrição do tipo do veículo não fornecida.");
                        else 
                            priceTableNew.VehicleType.Description = 
                                Functions.RemoveSpecialCharacter(priceTableNew.VehicleType.Description.Trim().ToUpper());
                    }
                }

                if (priceTableNew.Minutes == 0) throw new Exception("Minutos não fornecidos.");
                else if (priceTableNew.Minutes < 0) throw new Exception("Minutos inválidos.");

                if ((operation == EOperation.Insert) || (operation == EOperation.Update))
                {
                    if (priceTableNew.Value == 0) throw new Exception("Valor não fornecido.");
                    else if (priceTableNew.Value < 0) throw new Exception("Valor inválido.");

                    if (operation == EOperation.Update)
                    {
                        if (priceTableOld == null) throw new Exception("Tabela de preço antiga não fornecida.");

                        if (priceTableOld.VehicleType == null) throw new Exception("Tipo do veículo antigo não fornecido.");
                        else
                        {
                            if (priceTableOld.VehicleType.Description == null) throw new Exception("Descrição do tipo do veículo antigo não fornecida.");
                            else
                            {
                                if (string.IsNullOrEmpty(priceTableOld.VehicleType.Description.Trim())) 
                                    throw new Exception("Descrição do tipo do veículo antigo não fornecida.");
                                else
                                    priceTableOld.VehicleType.Description = 
                                        Functions.RemoveSpecialCharacter(priceTableOld.VehicleType.Description.Trim().ToUpper());
                            }
                        }

                        if (priceTableOld.Minutes == 0) throw new Exception("Minutos antigos não fornecidos.");
                        else if (priceTableOld.Minutes < 0) throw new Exception("Minutos antigos inválidos.");
                    }
                }

                result.Success = true;
                result.ResultObject = priceTableNew;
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
