<%@ Page Language="VB" AutoEventWireup="false" CodeFile="assignatmo.aspx.vb" Inherits="BASS.Run_DR_assignatmo" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Assign Atmofficer</title>
    <link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />

    <script language="javascript" type="text/javascript">
        function SetAtmOfficer(lblatmo1,lblatmo2,emp1id,emp2id)
        {
            
            var ddlatmo1  = document.getElementById('ddlatmo1')
            var ddlatmo2  = document.getElementById('ddlatmo2')
            
            
            var atmo1val = ddlatmo1.options[ddlatmo1.selectedIndex].value
            var atmo2val = ddlatmo2.options[ddlatmo2.selectedIndex].value
            if (atmo1val != atmo2val  )
            {
                if (atmo1val != 0 )
                {
                    var atmo1 = ddlatmo1.options[ddlatmo1.selectedIndex].text                    
                    var emp1name = atmo1.split('-')                    
                    window.opener.document.getElementById(lblatmo1).innerText=emp1name[0]                    
                    window.opener.document.getElementById(emp1id).value=ddlatmo1.options[ddlatmo1.selectedIndex].value
                    
                    if (atmo2val != 0)
                    {
                        var atmo2 = ddlatmo2.options[ddlatmo2.selectedIndex].text
                        var emp2name = atmo2.split('-')
                        window.opener.document.getElementById(lblatmo2).innerText=emp2name[0]
                        window.opener.document.getElementById(emp2id).value=ddlatmo2.options[ddlatmo2.selectedIndex].value
                    }
                    else 
                    {
                        window.opener.document.getElementById(lblatmo2).innerText=""
                        window.opener.document.getElementById(emp2id).value=0
                    }    
                }
                
                
            }
            
            if (Page_ClientValidate() == true){return true;} else{return false;}
        }
    </script>

</head>
<body bottommargin="0" topmargin="0" leftmargin="0" rightmargin="0">
    <form id="form1" runat="server">
        <table cellpadding="0" class="tan-border" cellspacing="0" border="0" width="100%">
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0">
                    <asp:Label runat="server" ID="lbltitle" Text="Assign Atm Officer"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" cellpadding="1" cellspacing="1" border="0">
                        <tr>
                            <td width="25%" valign="top">
                                <span class="normalTextSmallerBold">Atm Officer 1<font color="red"><b>*</b></font></span>
                            </td>

                             <td style="height: 20px" valign="top" >
                                   <%-- <asp:Label ID="Label5" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>--%>
                                    <table width="100%" cellpadding="0" border="0" cellspacing="0">
                                        <tr>
                                            <td width="25%">
                                                <asp:DropDownList ID="ddlatmo1branch" Width="175px" AutoPostBack="true"  runat="server"
                                                    CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                </asp:DropDownList>
                                            </td>
                                            <td width="75%">
                                                <asp:DropDownList ID="ddlatmo1"   runat="server" CssClass="fr2" DataTextField="fname"
                                                    DataValueField="employeeid" AutoPostBack="false">
                                                </asp:DropDownList>
                                                 <asp:RangeValidator ID="rvddlatmo1" runat="server" CssClass="normalTextSmaller"
                                                  Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="ddlatmo1"
                                                  Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                                            </td>
                                        </tr>
                                    </table>
                              </td>
                            <%--<td width="75%" valign="top">
                                <asp:DropDownList ID="ddlatmo1" Visible="true" runat="server" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>
                                <asp:RangeValidator ID="rvddlatmo1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please select atm officer 1 " ControlToValidate="ddlatmo1" Type="integer"
                                    MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                            </td>--%>
                        </tr>
                        <tr>
                            <td width="25%" valign="top">
                                <span class="normalTextSmallerBold">Atm Officer 2</span>
                            </td>

                            <td style="height: 20px" valign="top" bgcolor="#eeeeee">
                             <%--<asp:Label ID="lblatmoff2" Visible="false" runat="server" CssClass="normalTextSmallerBold"></asp:Label>--%>
                            <table width="100%" cellpadding="0" border="0" cellspacing="0">
                                <tr>
                                    <td width="25%">
                                        <asp:DropDownList ID="ddlatmo2branch" Width="175px" AutoPostBack="true"  runat="server"
                                            CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                        </asp:DropDownList>
                                    </td>
                                    <td width="75%">
                                        <asp:DropDownList ID="ddlatmo2" runat="server" CssClass="fr2"  DataTextField="fname"
                                            DataValueField="employeeid" AutoPostBack="false">
                                        </asp:DropDownList>
                                         <asp:CompareValidator EnableClientScript="true" CssClass="normalTextSmaller" runat="server" Type="Integer" Operator="NotEqual"
                                             ID="cvatmoff"   ControlToValidate="ddlatmo2" ControlToCompare="ddlatmo1"
                                           Display="Dynamic" ErrorMessage="Atm Officer1 & Atm Officer2 cannot be same.">
                                         </asp:CompareValidator>
                                    </td>
                                </tr>
                            </table>
            <%--    <asp:CompareValidator EnableClientScript="true" CssClass="normalTextSmaller" runat="server" Type="Integer" Operator="NotEqual"
                    ID="cvatmoff"   ControlToValidate="DDatmoff2" ControlToCompare="DDatmoff1"
                    Display="Dynamic" ErrorMessage="Atm Officer1 & Atm Officer2 cannot be same.">
                </asp:CompareValidator>--%>
            </td>
                          <%--  <td width="75%" bgcolor="#eeeeee" valign="top">
                                <asp:DropDownList ID="ddlatmo2" Visible="true" runat="server" DataTextField="fname"
                                    DataValueField="employeeid">
                                </asp:DropDownList>
                                <asp:CompareValidator ID="cvatmo2" CssClass="normalTextSmaller"  ErrorMessage="Atm Officer 1 & Atm Officer 2 cannot be same." ControlToCompare="ddlatmo1" Type="Integer" ControlToValidate="ddlatmo2" Operator="NotEqual" Display="Dynamic"  runat="server"></asp:CompareValidator>
                                
                            </td>--%>
                        </tr>
                        <tr>
                            <td width="100%" colspan="2" valign="top">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                        <tr>
                            <td colspan="2" width="100%">
                                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                                    EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                                    ShowSummary="True"></asp:ValidationSummary>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                            </td>
                            <td width="75%">
                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td width="100%" colspan="2" >
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                                                    <td width="10%">
                                                        <input type="submit" causesvalidation="false"  id="lbsubmit" runat="server" value="Submit" />
                                                    </td>
                                                    <td width="90%" align="left">
                                                        <input type="button" id="lbcancel" runat="server" value="Cancel" onclick="javascript:window.close();" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="25%" >                                
                            </td>
                            <td width="75%" >
                                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
