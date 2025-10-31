using EstacionamentoConsole_BLL;
using EstacionamentoConsole_Class;
using EstacionamentoConsole_Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstacionamentoConsole_Tests
{
    public class PriceTableTest
    {
        #region ..:: BLL ::..

            #region ..:: Standard ::..

                // Standard
                [Fact]
                public void Standard_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];
                        List<PriceTable> lstPriceTableSelect = [];

                    #endregion

                    // Act
                    result = PriceTableBLL.Standard(company, isWindows);

                    #region ..:: Assert ::..

                        Assert.True(result.Success);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;
                    
                        result = PriceTableBLL.Select(company, isWindows);
                        Assert.True(result.Success);

                        if (result.ResultObject != null) lstPriceTableSelect = (List<PriceTable>)result.ResultObject;

                        Assert.Equal(lstPriceTableStandard.Count, lstPriceTableSelect.Count);

                        bool bExists = false;
                        foreach(PriceTable priSt in lstPriceTableStandard)
                        {
                            priSt.VehicleType ??= new();

                            foreach(PriceTable priSe in lstPriceTableSelect)
                            {
                                priSe.VehicleType ??= new();

                                if ((((priSe.VehicleType.Description == priSt.VehicleType.Description)) && (priSe.Minutes == priSt.Minutes)) && 
                                    (priSe.Value == priSt.Value))
                                {
                                    bExists = true;
                                    break;
                                }
                        
                                Assert.True(bExists);
                            }
                        }

                        Assert.Null(result.Error);

                    #endregion
                }

            #endregion

            #region ..:: Select ::..

                // Select
                [Fact]
                public void Select_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;

                    #endregion

                    // Act
                    List<PriceTable> lstPriceTableMethod = [];
                    result = PriceTableBLL.Select(company, isWindows);

                    #region ..:: Assert ::..

                        Assert.True(result.Success);

                        if (result.ResultObject != null) lstPriceTableMethod = (List<PriceTable>)result.ResultObject;

                        Assert.Equal(lstPriceTableStandard.Count, lstPriceTableMethod.Count);

                        bool bExists = false;
                        foreach(PriceTable priSt in lstPriceTableStandard)
                        {
                            priSt.VehicleType ??= new();

                            foreach(PriceTable priMe in lstPriceTableMethod)
                            {
                                priMe.VehicleType ??= new();

                                if ((((priMe.VehicleType.Description == priSt.VehicleType.Description)) && (priMe.Minutes == priSt.Minutes)) && 
                                    (priMe.Value == priSt.Value))
                                {
                                    bExists = true;
                                    break;
                                }
                        
                                Assert.True(bExists);
                            }
                        }

                        Assert.Null(result.Error);

                    #endregion
                }

            #endregion

            #region ..:: Delete ::..

                public static IEnumerable<object[]> PriceTableDelete =>
                [
                    [ new PriceTable { VehicleType = new() { Description = " CARRO" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CARRO " }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = " CARRO " }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CÁRRO" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "carro" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 1.99 }],
                ];

                // Company null
                [Fact]
                public void Delete_CompanyNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Empresa não fornecida.", result.Error);
                }

                // Company empty
                [Fact]
                public void Delete_CompanyEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier null
                [Fact]
                public void Delete_CompanyIdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier empty
                [Fact]
                public void Delete_CompanyIdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier space
                [Fact]
                public void Delete_CompanyIdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = PriceTableBLL.Delete(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier digits other than 11
                [Fact]
                public void Delete_CompanyIdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = PriceTableBLL.Delete(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CPF
                [Fact]
                public void Delete_CompanyIdentifierInvalidCPF_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CNPJ
                [Fact]
                public void Delete_CompanyIdentifierInvalidCNPJ_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Price table null
                [Fact]
                public void Delete_Null_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Tabela de preço não fornecida.", result.Error);
                }

                // List null
                [Fact]
                public void Delete_ListNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Lista de tabelas de preços não fornecida.", result.Error);
                }

                // Empty
                [Fact]
                public void Delete_Empty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type null
                [Fact]
                public void Delete_VehicleTypeNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type description null
                [Fact]
                public void Delete_VehicleTypeDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = new() { Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description empty
                [Fact]
                public void Delete_VehicleTypeDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = new() { Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description space
                [Fact]
                public void Delete_VehicleTypeDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = new() { Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Minutes space
                [Fact]
                public void Delete_MinutesEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Minutos não fornecidos.", result.Error);
                }

                // Minutes invalid
                [Fact]
                public void Delete_MinutesInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = new() { Description = "CARRO" }, Minutes = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Minutos inválidos.", result.Error);
                }

                // Does not exist
                [Fact]
                public void Delete_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;

                    #endregion

                    // Act
                    result = PriceTableBLL.Delete(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 10.20 }, 
                        lstPriceTableStandard, company, true);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível excluir a tabela de preço. Motivo: Tabela de preço não encontrada!!!", result.Error);
                }

                // Delete
                [Theory]
                [MemberData(nameof(PriceTableDelete))]
                public void Delete_BLL(PriceTable priceTable)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;

                        result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 2.99 }, 
                            lstPriceTableStandard, company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);

                    #endregion

                    // Act
                    List<PriceTable> lstPriceTableMethod = [];
                    result = PriceTableBLL.Delete(priceTable, lstPriceTableStandard, company, isWindows);

                    #region ..:: Assert ::..

                        #region ..:: Method ::..

                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstPriceTableMethod = (List<PriceTable>)result.ResultObject;

                            Assert.Equal(lstPriceTableStandard.Count, lstPriceTableMethod.Count);

                            bool bExists = false;
                            foreach(PriceTable priSt in lstPriceTableStandard)
                            {
                                priSt.VehicleType ??= new();

                                foreach(PriceTable priMe in lstPriceTableMethod)
                                {
                                    priMe.VehicleType ??= new();

                                    if ((((priSt.VehicleType.Description == priMe.VehicleType.Description)) && (priSt.Minutes == priMe.Minutes)) && 
                                        (priSt.Value == priMe.Value))
                                    {
                                        bExists = true;
                                        break;
                                    }
                        
                                    Assert.True(bExists);
                                }
                            }

                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<PriceTable> lstPriceTableSelect = [];
                            result = PriceTableBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstPriceTableSelect = (List<PriceTable>)result.ResultObject;

                            bExists = false;
                            foreach(PriceTable priMe in lstPriceTableMethod)
                            {
                                priMe.VehicleType ??= new();

                                foreach(PriceTable priSe in lstPriceTableSelect)
                                {
                                    priSe.VehicleType ??= new();

                                    if ((((priMe.VehicleType.Description == priSe.VehicleType.Description)) && (priMe.Minutes == priSe.Minutes)) && 
                                        (priMe.Value == priSe.Value))
                                    {
                                        bExists = true;
                                        break;
                                    }
                        
                                    Assert.True(bExists);
                                }
                            }

                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Insert ::..

                public static IEnumerable<object[]> PriceTableInsert =>
                [
                    [ new PriceTable { VehicleType = new() { Description = " CARRO" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CARRO " }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = " CARRO " }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CÁRRO" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "carro" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 1.99 }],
                ];

                // Company null
                [Fact]
                public void Insert_CompanyNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Empresa não fornecida.", result.Error);
                }

                // Company empty
                [Fact]
                public void Insert_CompanyEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier null
                [Fact]
                public void Insert_CompanyIdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier empty
                [Fact]
                public void Insert_CompanyIdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier space
                [Fact]
                public void Insert_CompanyIdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = PriceTableBLL.Insert(null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier digits other than 11
                [Fact]
                public void Insert_CompanyIdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = PriceTableBLL.Insert(null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CPF
                [Fact]
                public void Insert_CompanyIdentifierInvalidCPF_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CNPJ
                [Fact]
                public void Insert_CompanyIdentifierInvalidCNPJ_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Price table null
                [Fact]
                public void Insert_Null_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Tabela de preço não fornecida.", result.Error);
                }

                // List null
                [Fact]
                public void Insert_ListNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Lista de tabelas de preços não fornecida.", result.Error);
                }

                // Empty
                [Fact]
                public void Insert_Empty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type null
                [Fact]
                public void Insert_VehicleTypeNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type description null
                [Fact]
                public void Insert_VehicleTypeDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description empty
                [Fact]
                public void Insert_VehicleTypeDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description space
                [Fact]
                public void Insert_VehicleTypeDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Minutes space
                [Fact]
                public void Insert_MinutesEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Minutos não fornecidos.", result.Error);
                }

                // Minutes invalid
                [Fact]
                public void Insert_MinutesInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Minutos inválidos.", result.Error);
                }

                // Exists
                [Fact]
                public void Insert_Exists_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;

                    #endregion

                    // Act
                    result = PriceTableBLL.Insert(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 15, Value = 4.19 }, 
                        lstPriceTableStandard, company, true);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível inserir a tabela de preço. Motivo: Já existe essa tabela de preço cadastrada!!!", result.Error);
                }

                // Insert
                [Theory]
                [MemberData(nameof(PriceTableInsert))]
                public void Insert_BLL(PriceTable priceTable)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableSelect = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableSelect = (List<PriceTable>)result.ResultObject;

                    #endregion

                    // Act
                    List<PriceTable> lstPriceTableMethod = [];
                    result = PriceTableBLL.Insert(priceTable, lstPriceTableSelect, company, isWindows);

                    priceTable.VehicleType ??= new();

                    #region ..:: Assert ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstPriceTableMethod = (List<PriceTable>)result.ResultObject;

                            bool bExist = false;
                            foreach(PriceTable pri in lstPriceTableMethod)
                            {
                                pri.VehicleType ??= new();

                                if ((((priceTable.VehicleType.Description == pri.VehicleType.Description)) && (priceTable.Minutes == pri.Minutes)) && 
                                    (priceTable.Value == pri.Value)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            result = PriceTableBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstPriceTableSelect = (List<PriceTable>)result.ResultObject;

                            bExist = false;
                            foreach(PriceTable pri in lstPriceTableSelect)
                            { 
                                pri.VehicleType ??= new();

                                if ((((priceTable.VehicleType.Description == pri.VehicleType.Description)) && (priceTable.Minutes == pri.Minutes)) && 
                                    (priceTable.Value == pri.Value)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

            #region ..:: Update ::..

                public static IEnumerable<object[]> PriceTableUpdate =>
                [
                    [ new PriceTable { VehicleType = new() { Description = " CARRO" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CARRO " }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = " CARRO " }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CÁRRO" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "carro" }, Minutes = 20, Value = 1.99 }],
                    [ new PriceTable { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 1.99 }],
                ];

                // Company null
                [Fact]
                public void Update_CompanyNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, null, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Empresa não fornecida.", result.Error);
                }

                // Company empty
                [Fact]
                public void Update_CompanyEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, new(), isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier null
                [Fact]
                public void Update_CompanyIdentifierNull_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, new() { Identifier = null }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier empty
                [Fact]
                public void Update_CompanyIdentifierEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, new() { Identifier = "" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CNPJ/CPF da empresa não fornecido.", result.Error);
                }

                // Company identifier space
                [Fact]
                public void Update_CompanyIdentifierSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = PriceTableBLL.Update(null, null, null, new() { Identifier = " " }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier digits other than 11
                [Fact]
                public void Update_CompanyIdentifierDigitsOtherThan11_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion
                    
                    // Act
                    result = PriceTableBLL.Update(null, null, null, new() { Identifier = "000000000000" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CNPJ/CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CPF
                [Fact]
                public void Update_CompanyIdentifierInvalidCPF_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, new() { Identifier = "06829965641" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CPF da empresa inválido.", result.Error);
                }

                // Company identifier invalid CNPJ
                [Fact]
                public void Update_CompanyIdentifierInvalidCNPJ_BLL()
                {
                    #region ..:: Arrange ::..

                        #region ..:: Check SO ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, new() { Identifier = "51000811000124" }, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: CNPJ da empresa inválido.", result.Error);
                }

                // Price table null
                [Fact]
                public void Update_Null_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, null, null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tabela de preço não fornecida.", result.Error);
                }

                // List null
                [Fact]
                public void Update_ListNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new(), null, company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Lista de tabelas de preços não fornecida.", result.Error);
                }

                // Empty
                [Fact]
                public void Update_Empty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new(), [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type null
                [Fact]
                public void Update_VehicleTypeNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = null }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tipo do veículo não fornecido.", result.Error);
                }

                // Vehicle type description null
                [Fact]
                public void Update_VehicleTypeDescriptionNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = new() { Description = null } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description empty
                [Fact]
                public void Update_VehicleTypeDescriptionEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = new() { Description = "" } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Vehicle type description space
                [Fact]
                public void Update_VehicleTypeDescriptionSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = new() { Description = " " } }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Descrição do tipo do veículo não fornecida.", result.Error);
                }

                // Minutes space
                [Fact]
                public void Update_MinutesEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = new() { Description = "CARRO" }, Minutes = 0 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Minutos não fornecidos.", result.Error);
                }

                // Minutes invalid
                [Fact]
                public void Update_MinutesInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = new() { Description = "CARRO" }, Minutes = -1 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Minutos inválidos.", result.Error);
                }

                // Price table old null
                [Fact]
                public void Update_PriceTableOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(null, new() { VehicleType = new() { Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, 
                        isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tabela de preço antiga não fornecida.", result.Error);
                }

                // Price table old empty
                [Fact]
                public void Update_PriceTableEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new(), new() { VehicleType = new() { Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], 
                        company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tipo do veículo antigo não fornecido.", result.Error);
                }

                // Vehicle type old null
                [Fact]
                public void Update_VehicleTypeOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = null }, new() { VehicleType = new() { Description = "CARRO" }, Minutes = 15, 
                        Value = 4.19 } , [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tipo do veículo antigo não fornecido.", result.Error);
                }

                // Vehicle type description old null
                [Fact]
                public void Update_VehicleTypeDescriptionOldNull_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = new() { Description = null } }, new() { VehicleType = new() { 
                        Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Descrição do tipo do veículo antigo não fornecida.", result.Error);
                }

                // Vehicle type description old empty
                [Fact]
                public void Update_VehicleTypeDescriptionOldEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = new() { Description = "" } }, new() { VehicleType = new() { 
                        Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Descrição do tipo do veículo antigo não fornecida.", result.Error);
                }

                // Vehicle type description old space
                [Fact]
                public void Update_VehicleTypeDescriptionOldSpace_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = new() { Description = " " } }, new() { VehicleType = new() { 
                        Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Descrição do tipo do veículo antigo não fornecida.", result.Error);
                }

                // Minutes old space
                [Fact]
                public void Update_MinutesOldEmpty_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 0 }, new() { VehicleType = new() { 
                        Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Minutos antigos não fornecidos.", result.Error);
                }

                // Minutes old invalid
                [Fact]
                public void Update_MinutesOldInvalid_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = new() { Description = "CARRO" }, Minutes = -1 }, new() { VehicleType = new() { 
                        Description = "CARRO" }, Minutes = 15, Value = 4.19 }, [], company, isWindows);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Minutos antigos inválidos.", result.Error);
                }

                // Update - Does not exist
                [Fact]
                public void Update_DoesNotExist_BLL()
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;

                    #endregion

                    // Act
                    result = PriceTableBLL.Update(new() { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 10.20 }, 
                        new() { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 11.20 }, lstPriceTableStandard, company, true);

                    // Assert
                    Assert.False(result.Success);
                    Assert.Null(result.ResultObject);
                    Assert.Equal("Não foi possível alterar a tabela de preço. Motivo: Tabela de preço não encontrada!!!", result.Error);
                }

                // Update
                [Theory]
                [MemberData(nameof(PriceTableUpdate))]
                public void Update_BLL(PriceTable priceTable)
                {
                    #region ..:: Arrange ::..

                        Company company = new() { Identifier = "00000000000000" };

                        #region ..:: Check OS ::..

                            Result result = Functions.IsWindows();
                            if (!result.Success) throw new Exception(result.Error);

                            bool isWindows = true;
                            if (result.ResultObject != null) isWindows = (bool)result.ResultObject;

                        #endregion

                        List<PriceTable> lstPriceTableStandard = [];

                        result = PriceTableBLL.Standard(company, isWindows);
                        if (!result.Success) throw new Exception(result.Error);
                        if (result.ResultObject != null) lstPriceTableStandard = (List<PriceTable>)result.ResultObject;

                        result = PriceTableBLL.Insert(new PriceTable { VehicleType = new() { Description = "CARRO" }, Minutes = 20, Value = 2.99 },
                            lstPriceTableStandard, company, isWindows);

                        if (!result.Success) throw new Exception(result.Error);

                        priceTable.VehicleType ??= new();

                        double dValorNew = 2.99;

                    #endregion   

                    // Act
                    List<PriceTable> lstPriceTableMethod = [];

                    result = PriceTableBLL.Update(priceTable, new() { VehicleType = priceTable.VehicleType,
                        Minutes = priceTable.Minutes, Value = dValorNew }, lstPriceTableStandard, company, isWindows);

                    #region ..:: Arrange ::..

                        #region ..:: Method ::..
                    
                            Assert.True(result.Success);

                            if (result.ResultObject != null) lstPriceTableMethod = (List<PriceTable>)result.ResultObject;

                            bool bExist = false;
                            foreach(PriceTable pri in lstPriceTableMethod)
                            { 
                                pri.VehicleType ??= new();

                                if ((((priceTable.VehicleType.Description == pri.VehicleType.Description)) && (priceTable.Minutes == pri.Minutes)) && 
                                    (dValorNew == pri.Value)) bExist = true; 
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                        #region ..:: Select ::..

                            List<PriceTable> lstPriceTableSelect = [];
                            result = PriceTableBLL.Select(company, isWindows);

                            Assert.True(result.Success);
                    
                            if (result.ResultObject != null) lstPriceTableSelect = (List<PriceTable>)result.ResultObject;

                            bExist = false;
                            foreach(PriceTable pri in lstPriceTableSelect)
                            { 
                                pri.VehicleType ??= new();

                                if ((((priceTable.VehicleType.Description == pri.VehicleType.Description)) && (priceTable.Minutes == pri.Minutes)) && 
                                    (dValorNew == pri.Value)) bExist = true;
                            }

                            Assert.True(bExist);
                            Assert.Null(result.Error);

                        #endregion

                    #endregion
                }

            #endregion

        #endregion
    }
}
