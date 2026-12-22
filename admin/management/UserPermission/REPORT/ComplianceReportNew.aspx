<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.ComplainceReportNew" CodeFile="ComplianceReportNew.aspx.vb"
    MasterPageFile="~/MPAdminMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../../../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Permission Report</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }


    </script>

    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" Text="Permission Report" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <div>
    <table width="100%">
   
    <tr>
    <td width="25%">
    <span class="normalTextSmallerBold">Interface<font color="red"><b>*</b></font></span>
    
    </td>
    <td width="75%">
    <asp:DropDownList ID="ddlinterface" Width="175" runat="server" DataTextField="interfacename" DataValueField="interfaceid" ></asp:DropDownList>
    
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
                    Display="Dynamic" ErrorMessage="Please enter proper Date  Ex. DD/MM/YYYY"
                    ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            
    </td>
    </tr>

    <tr>
    <td width="25%" >
    <span class="normalTextSmallerBold">Days</span>
   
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
   
     <asp:RadioButton ID="rdbactiveuser" GroupName="reporttypegroup" CssClass="normalTextSmallerBold" runat="server" Text="Active User"   /><br />
     <asp:RadioButton ID="rdbgroppermision" GroupName="reporttypegroup"  CssClass="normalTextSmallerBold" runat="server" Text="Group Permission" /><br />
     <asp:RadioButton ID="rdbdeleteaccount" GroupName="reporttypegroup"  CssClass="normalTextSmallerBold" runat="server" Text="Delete Account" /><br />
     <asp:RadioButton ID="rdbdormat" GroupName="reporttypegroup"  CssClass="normalTextSmallerBold" runat="server" Text="Dormat User" /><br />
     <asp:RadioButton ID="rdbadminaccount" GroupName="reporttypegroup"  CssClass="normalTextSmallerBold" runat="server" Text="Admin Account Report" /><br />
     <asp:RadioButton ID="rdbgeneric" GroupName="reporttypegroup"  CssClass="normalTextSmallerBold" runat="server" Text="Generic Report" /><br />
     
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
    
</asp:Content>
