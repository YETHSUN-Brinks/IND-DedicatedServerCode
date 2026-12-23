<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CheckDataEntry.ascx.cs"
    Inherits="UserControls_CheckDataEntry" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.GridControls" tagprefix="ig" %>
<style type="text/css">
    .style1
    {
        height: 26px;
    }
    .style2
    {
        height: 23px;
    }
    tbody.pointer > tr > td
    {
        cursor: hand;
    }
    table
    {
        border-collapse: collapse;
        border-spacing: 0;
    }
</style>
<script type="text/javascript">

    function conformation() {

        alert("sgdg");

        if (confirm('Are you sure you want to Delete this record?') == true) {
            return true;
        }
        else {
            return false;
        }
    }

    function ValidatebanknameSelection(source, arguments) {

        var bankname = document.getElementById("<%= WDDbankname.ClientID %>");
        if (null != bankname) {
            alert(iValue);
            var iValue = new Number(bankname[bankname.SelectedItemIndex].value);

            arguments.IsValid = (iValue > 0);
        }
        else {
            arguments.IsValid = false;
        }
    }

    function Movefocus() {
        document.getElementById("<%= WDDbankname.ClientID  %>>").focus();
    }

    
</script>
<div>
    <table >
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="rgb(246, 246, 246)" colspan="6">
                <asp:Label ID="Label9" Text="Please Enter Cheque Pickup Information" runat="server"
                    Font-Bold="true" Font-Size="Medium" ForeColor="Black"></asp:Label>
            </td>
        </tr>
        <tr>
              <td class="style2" valign="bottom" style="width: 10%">
                            <asp:Label ID="Label5" Text="Cheque Type :" runat="server"></asp:Label>
                 </td>
            <td style="width: 12%" valign="bottom">
                <asp:Label ID="Label3" Text="Bank Name :" runat="server"></asp:Label>
            </td>
            <td style="width: 18%" valign="bottom">
                <asp:Label ID="Label10" Text="PayName :" runat="server"></asp:Label>
            </td>
            <td style="width: 13%" valign="bottom">
                <asp:Label ID="Label1" Text="Amount :" runat="server"></asp:Label>
            </td>
            <td style="width: 10%">
                <asp:Label ID="Label2" Text="Cheque Date :" runat="server"></asp:Label>
            </td>
            <td style="width: 22%; display:none" valign="bottom">
                <asp:Label ID="Label4" Text="Customer Name :" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>

          <td class="style1" valign="top" style="width: 10%">
                            <ig:WebDropDown ID="Wddchequetype" EnableAutoFiltering="Client" AutoSelectOnMatch="false"
                                ValueField="ChecktypeId" TextField="ChecktypeDesc" runat="server" 
                                Width="145px" onselectionchanged="Wddchequetype_SelectionChanged1" 
                                AutoPostBack="true" AutoFilterQueryType="Contains" >
                            </ig:WebDropDown>
                        </td>
            <td class="style1" valign="top" style="width: 12%" >
           <%-- 150px--%>

                <ig:WebDropDown ID="WDDbankname" ValueField="BankId" EnableAutoFiltering="Client"
                    TextField="BankName" runat="server" Width="157px" 
                    AutoSelectOnMatch="false" AutoFilterQueryType="Contains">
                </ig:WebDropDown>
            </td>
            <td class="style1" valign="top" style="width: 18%">
            <%--95--%>
                <asp:TextBox ID="txtpayname" Width="95%" runat="server" MaxLength="30" Height="17px" CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator  ID="Rfdpayname" Display="None" ValidationGroup="Cheque"
                    ControlToValidate="txtpayname" runat="server" ErrorMessage="Enter PayName"></asp:RequiredFieldValidator>
            </td>
            <td class="style1" valign="top" style="width: 13%">
           <%-- 95%--%>
                <asp:TextBox ID="txtamt" Width="95%" runat="server" Height="17px" ></asp:TextBox>
                <asp:RequiredFieldValidator Display="None" ValidationGroup="Cheque" ID="Rfvamt" ControlToValidate="txtamt"
                    runat="server" ErrorMessage="Enter Amount"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ValidationGroup="Cheque" ID="REVa2" ControlToValidate="txtamt"
                    ValidationExpression="((\d+)((\.\d{1,2})?))$" Display="None" EnableClientScript="true"
                    ErrorMessage="Please enter valid integer or decimal number with 2 decimal places."
                    runat="server" />
            </td>
            <td class="style1" valign="top" style="width: 10%">
            <%--95%--%>
                <ig:WebDatePicker ID="WDatePickcheckdate" DisplayModeFormat="dd/MM/yyyy" Width="95%" runat="server">
                </ig:WebDatePicker>
                <asp:RequiredFieldValidator Display="None" ID="RequiredFieldValidator1" ValidationGroup="Cheque"
                    ControlToValidate="WDatePickcheckdate" runat="server" ErrorMessage="Date"></asp:RequiredFieldValidator>
                <%-- <asp:TextBox ID="txtcheckdate" runat="server" Width="75px" CssClass="fr2"></asp:TextBox>
                 <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                    ControlToValidate="txtcheckdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                    ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic">
                                </asp:RegularExpressionValidator>--%>
            </td>
            <td class="style1" valign="top" style="width: 20%; display:none">
           <%-- 100%--%>
                <asp:TextBox ID="txtcustomername" MaxLength="30" runat="server" Height="17px" Width="100%" CssClass="fr2"></asp:TextBox>
                <%-- <asp:RequiredFieldValidator Display="None" ID="RFVcustomername" ValidationGroup="Cheque"
                    ControlToValidate="txtcustomername" runat="server" ErrorMessage="Enter CustomerName"></asp:RequiredFieldValidator>--%>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <table>
                    <tr>
                        <td class="style2" style="width: 21%; vertical-align: bottom" valign="bottom">
                            <asp:Label ID="Label6" Text="Account No :" runat="server"></asp:Label>
                        </td>
                        <td class="style2" valign="bottom">
                            <asp:Label ID="lbltitle" Text="Cheque No :" runat="server"></asp:Label>
                            <%--   <asp:Label ID="Label7" Text="PayName :" runat="server"></asp:Label>--%>
                        </td>
                     
                        <td class="style2" valign="bottom">
                            <asp:Label ID="Label8" Text="Remarks :" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="style1" valign="top" style="width: 21%">
                            <asp:TextBox ID="txtaccountno" Width="95%" Height="17px" MaxLength="18" runat="server" CssClass="fr2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="Rfvaccountno" ValidationGroup="Cheque" ControlToValidate="txtaccountno"
                                runat="server" ErrorMessage="Enter Accountno" Display="None"></asp:RequiredFieldValidator>
                            <%--<asp:RegularExpressionValidator ValidationGroup="Cheque" ID="REV3" ControlToValidate="txtaccountno"
                                ValidationExpression="\d+" Display="None" EnableClientScript="true" ErrorMessage="Enter Accountno numbers only"
                                runat="server" />--%>
                        </td>
                        <td style="width: 20%" class="style1" valign="top">
                            <asp:TextBox ID="txtcheckno" runat="server" Width="95%" Height="17px" MaxLength="6"
                                CssClass="fr2"></asp:TextBox>
                            <asp:RequiredFieldValidator Display="None" ValidationGroup="Cheque" ID="Rfvchequeno"
                                ControlToValidate="txtcheckno" runat="server" ErrorMessage="Enter Chequeno"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ValidationGroup="Cheque" ID="RExprVa1" ControlToValidate="txtcheckno"
                                ValidationExpression="\d+" Display="None" EnableClientScript="true" ErrorMessage=" Enter Chequeno numbers only"
                                runat="server" />
                            <%-- <asp:TextBox ID="txtpayname" Width="95%" runat="server"  CssClass="fr2"></asp:TextBox>
                <asp:RequiredFieldValidator Visible="false" ID="Rfdpayname" Display="None" ValidationGroup="Cheque" ControlToValidate="txtpayname" runat="server"
                    ErrorMessage="Enter Name" ></asp:RequiredFieldValidator>--%>
                        </td>
                      
                        <td class="style1" valign="top" style="width: 15%">
                            <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" Height="23px" TextMode="MultiLine"></asp:TextBox>
                            <asp:Label ID="lblatmid" Visible="false" runat="server"></asp:Label>
                        </td>
                        <td valign="top" style="width: 20%">
                            &nbsp;<asp:Button ID="btnsave" Text="Save" runat="server" OnClick="btnsave_Click"
                                ValidationGroup="Cheque" />
                            &nbsp;&nbsp;
                            <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" />
                            <asp:HiddenField ID="lblchektranid" runat="server" />
                            <asp:Label ID="lblrundate" Visible="false" runat="server" />
                            <asp:HiddenField ID="hfbranchid" runat="server" />
                            <asp:HiddenField ID="hfbilltocustid" runat="server" />
                            <asp:HiddenField ID="hfcustid" runat="server" />
                            <asp:HiddenField ID="hfroutetype" runat="server" />
                            <asp:HiddenField ID="hfrouteno" runat="server" />
                            <asp:HiddenField ID="hftype" runat="server" />
                            <asp:HiddenField ID="hfatmno" runat="server" />
                        </td>
                        <td>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <asp:ValidationSummary ID="ValidationSummary1" ValidationGroup="Cheque" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <asp:Label ID="lblstatus" runat="server" ForeColor="Red" Font-Italic="true" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <ig:WebDataGrid runat="server" Width="100%" ID="wdgcheque" Height="350px" AutoGenerateColumns="False"
                    EnableDataViewState="True" OnItemCommand="wdgcheque_ItemCommand" ItemCssClass="pointer"
                    OnPageIndexChanged="wdgcheque_PageIndexChanged" 
                    ondatafiltered="wdgcheque_DataFiltered" EnableAjax="false" 
                    oninit="wdgcheque_Init"  >
                    <Columns>
                        <ig:TemplateDataField Key="edit">
                            <ItemTemplate>
                                <asp:ImageButton runat="server" ID="ibedit" AccessKey="S" CommandName="Edit" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'
                                    ImageUrl="~/Images/icon-pencil.gif" AlternateText="Edit"></asp:ImageButton>
                                <asp:ImageButton runat="server" ID="ibdelete" CommandName="delete" OnClientClick="return conformation();"
                                    CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'
                                    ImageUrl="~/Images/icon-delete.gif" AlternateText="delete"></asp:ImageButton>
                            </ItemTemplate>
                        </ig:TemplateDataField>
                        <ig:BoundDataField Header-Text="BankName" DataFieldName="BankName" Key="BankName">
                            <Header Text="Bank Name"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="PayName" DataFieldName="PaymentName" Key="PaymentName">
                            <Header Text="Pay Name"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Amount" DataFieldName="Amount" Key="Amount">
                            <Header Text="Amount"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Date" DataFieldName="CheckDate" Key="CheckDate">
                            <Header Text="Date"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Customer Name" Width="140px" Hidden="true" DataFieldName="CustomerName"
                            Key="CustomerName" DataType="System.Int64">
                            <Header Text="Customer Name"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Account Number" DataFieldName="AccountNumber" Key="AccountNumber">
                            <Header Text="Account No"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Cheque Number" DataFieldName="CheckNumber" Key="CheckNumber">
                            <Header Text="Cheque No"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Cheque Type" DataFieldName="CheckType" Key="CheckType">
                            <Header Text="Cheque Type"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="Remarks" DataFieldName="Remarks" Key="Remarks">
                            <Header Text="Remarks"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="CheckTansId" Hidden="true" DataFieldName="CheckTansId"
                            Key="CheckTansId">
                            <Header Text="CheckTansId"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="BankId" Hidden="true" DataFieldName="BankId" Key="BankId">
                            <Header Text="BankId"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField Header-Text="CheckType" Hidden="true" DataFieldName="CheckTypeID"
                            Key="CheckTypeID">
                            <Header Text="CheckType"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Filtering>
                        </ig:Filtering>
                        <ig:Paging PageSize="6">
                        </ig:Paging>
                        <ig:Selection CellClickAction="Row" RowSelectType="Single">
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
            </td>
        </tr>
    </table>
</div>
