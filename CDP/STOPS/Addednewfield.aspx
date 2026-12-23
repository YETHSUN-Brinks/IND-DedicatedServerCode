<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Addednewfield.aspx.vb" Inherits="STOPS_Addednewfield" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">
       
        //Except only numbers for Age textbox
        function onlyNumbers(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }      
</script>

</head>
<body>
    <form id="form1" runat="server">
    <%--<div style="text-align: center;">
        <div style="margin: 0 auto; text-align: left;">--%>
            <table width="500px"  cellspacing="0" cellpadding="0" border="0" ><%--class="tan-border"--%>
                <tr>
                    <td  class="tableHeaderText" height="10" align="left" bgcolor="#117fc0" colspan="2"
                        valign="top"> <%----%>
                        <asp:Label ID="lbltitle" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="lblbranch" runat="server" Text="Branch :"></asp:Label>
                    </td>
                    <td valign="top" align="left" bgcolor="#eeeeee">
                        <asp:Label ID="lbltextbranch" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="lblstopname" runat="server" Text="Stop Name :"></asp:Label>
                    </td>
                    <td valign="top" align="left">
                        <asp:Label ID="lbltextstopnm" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="lblstopdesc" runat="server" Text="Stop Desc :"></asp:Label>
                    </td>
                    <td valign="top" align="left">
                        <asp:Label ID="lbltxtstopdesc" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="lbldate" runat="server" Text="Pickup Date :"></asp:Label>
                    </td>
                    <td valign="top" align="left" bgcolor="#eeeeee">
                        <asp:Label ID="lblpickdate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="lbldepslipno" runat="server" Text="Deposite Slip No :"></asp:Label>
                    </td>
                    <td valign="top" align="left">
                        <asp:Label ID="lbldeps" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="Label2" runat="server" CssClass="normaltextsmallerbold" Text="Shift No : "></asp:Label>
                        <font color="red"><b>*</b></font>
                    </td>
                    <td valign="top" align="left" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtshiftno" runat="server" CssClass="fr2" Width="150" MaxLength="50" onkeypress="return onlyNumbers(event)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" Display="Dynamic"
                            EnableClientScript="True" CssClass="normaltextsmaller" ErrorMessage="Please Enter ShiftNo"
                            ControlToValidate="txtshiftno" ForeColor="Red"></asp:RequiredFieldValidator>
                   <%--    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtshiftno" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+" ForeColor="red"></asp:RegularExpressionValidator>
--%>                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="Label3" runat="server" CssClass="normaltextsmallerbold" Text="POS No : "></asp:Label>
                        <font color="red"><b>*</b>
                    </td>
                    <td valign="top" align="left">
                        <asp:TextBox ID="txtposno" runat="server" CssClass="fr2" Width="150" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" Display="Dynamic"
                            EnableClientScript="True" CssClass="normaltextsmaller" ErrorMessage="Please Enter PSO No"
                            ControlToValidate="txtposno" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="50%">
                        <asp:Label ID="Label1" runat="server" CssClass="normaltextsmallerbold" Text="Casher No : "></asp:Label>
                        <font color="red"><b>*</b>
                    </td>
                    <td valign="top" align="left" bgcolor="#eeeeee">
                        <asp:TextBox ID="txtcashno" runat="server" CssClass="fr2" Width="150" MaxLength="50" onkeypress="return onlyNumbers(event)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator3" runat="server" Display="Dynamic"
                            EnableClientScript="True" CssClass="normaltextsmaller" ErrorMessage="Please Enter Casher No"
                            ControlToValidate="txtcashno" ForeColor="Red"></asp:RequiredFieldValidator>
                     <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="txtcashno" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+" ForeColor="red"></asp:RegularExpressionValidator>
--%>                    </td>
                </tr>
                <br />
                <tr>
                    <td width="100%" colspan="2">
                        <table cellspacing="2" cellpadding="3" width="100%" border="0">
                            <tr>
                                <td width="25%">
                                </td>
                                <%--<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s">
											</td>--%>
                                <td valign="top" align="left" width="15%">
                                    <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                        accesskey="s">
                                </td>
                                <td valign="top" align="left" width="10%">
                                    <input id="btnclose" runat="server" type="button" onclick="javascript:window.close();"
                                        value="Cancel" accesskey="c">
                                    <td>
                                        &nbsp;
                                    </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="left" width="25%" colspan="2">
                        <asp:Label ID="lblmessage" runat="server" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <asp:HiddenField runat="server" ID="lblcdpid"></asp:HiddenField>
            </table>
       <%-- </div>
    </div>--%>
    </form>
</body>
</html>
