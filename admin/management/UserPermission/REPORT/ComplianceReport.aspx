<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ComplianceReport.aspx.vb" Inherits="management_UserPermission_REPORT_ComplianceReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <table width="100%">
    <tr>

    <td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2" style="HEIGHT: 10px">
    <asp:label id="lbltitle" Text="ComplianceReport" Runat="server"> </asp:label>
    </td>
    </tr>
    <tr>
    <td width="25%">
    <span class="normalTextSmallerBold">Interface<font color="red"><b>*</b></font></span>
    
    </td>
    <td width="75%">
    <asp:DropDownList ID="ddlinterface" Width="175" runat="server" ></asp:DropDownList>

    <asp:RequiredFieldValidator ID="rfvinterface" CssClass="normalTextSmallerBold" ControlToValidate="ddlinterface" runat="server" Display="Static" ErrorMessage="Please Select Interface Name"></asp:RequiredFieldValidator>
    
    </td>
    </tr>
    <tr>
    <td width=25% >
     <span class="normalTextSmallerBold">From Date<font color="red"><b>*</b></font></span>
    
    </td>
    <td width="75%"  bgcolor="#eeeeee">
    <asp:TextBox runat="server" ID="txtfromdate" ></asp:TextBox>
    <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Start Date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. DD/MM/YYYY" ControlToValidate="txtfromdate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
               
    </td>
    </tr>
    <tr>
    <td width=25% >
    <span class="normalTextSmallerBold">To Date<font color="red"><b>*</b></font></span>
    
    </td>
    <td width="75%">
    <asp:TextBox runat="server" ID="txttodate" ></asp:TextBox>
      <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter To Date" ControlToValidate="txttodate"></asp:RequiredFieldValidator>
     <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper Date of Birth Ex. 01/02/2005"
                    ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            
    </td>
    </tr>

    <tr>
    <td width="25%" >
    <span class="normalTextSmallerBold">Days<font color="red"><b>*</b></font></span>
   
    </td>
    <td width="75%"  bgcolor="#eeeeee">

    <asp:TextBox runat="server" ID="txtdays" ></asp:TextBox>
    </td>
    </tr>
    <tr>
    <td width="25%" valign="top">
       <span class="normalTextSmallerBold">Report Type<font color="red"><b>*</b></font></span>
     
    </td>
    <td width="75%">
    <asp:RadioButton runat="server" Text="Active User" /><br />
     <asp:RadioButton ID="RadioButton1" runat="server" Text="Active User" /><br />
     <asp:RadioButton ID="RadioButton2" runat="server" Text="Group Permission" /><br />
     <asp:RadioButton ID="RadioButton3" runat="server" Text="Delete Account" /><br />
     <asp:RadioButton ID="RadioButton4" runat="server" Text="Dormat User" /><br />
     <asp:RadioButton ID="RadioButton5" runat="server" Text="Admin Account Report" /><br />
     <asp:RadioButton ID="RadioButton6" runat="server" Text="Generic Report" /><br />
     
    </td>
    </tr>
    <tr>
    <td width="25%">
    </td>
    <td colspan="2" align="left" >
    <asp:Button ID="btnsubmit" Text="Submit"  runat="server"  />
    </td>
    </tr>
    </table>
    
    </div>
    </form>
</body>
</html>
