<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AtmTransfer.aspx.vb" Inherits="BASS.Run_DR_AtmTransfer" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>ATM Transfer</title>
    <link href="../../css/styles.css" type="text/css" rel="stylesheet">

    <script language="javascript">
        function SelectAll(chkVal, idVal, conName) {
            var conlength = conName.length;
            var frm = document.forms[0];
            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }

        function CheckATM() {
            var run = document.getElementById("ddlrouteno");
            if (run.value == 0) {
                alert("Please select atleast one Route No");
                return false;
            }
            else {
                if (confirm("Do you want to tranfer ATM?") == true) {
                    if (Page_ClientValidate() == true) { return true; }
                    else { return false; }
                }
                else
                    return false;
            }
        }







        function CountCB(checkboxname) {
            var frm = document.forms[0];
            var vCount = 0;
            for (i = 0; i < frm.length; i++) {
                if (frm.elements[i].name.indexOf(checkboxname) != -1) {
                    if (frm.elements[i].checked == true) {
                        vCount++;
                    }
                }
            }
            return vCount;
        }



        function selectcheckbox(day, dayname) {
            var chmon = document.getElementById("rptatmstop_ctl00_chk" + dayname + "");
            var cnt = document.getElementById("hdncnt");
            var no = 0;

            for (i = 1; i <= cnt.value; i++) {
                no = i;
                if (no < 10) {
                    var ch = document.getElementById("rptatmstop_ctl0" + i + "_chklist_" + day + "");
                    alert(ch.label + " " + chmon.innerHTML);
                    if (ch != null) {

                        if (chmon.checked == true) {
                            ch.checked = true;
                        }
                        else {
                            ch.checked = false;
                        }
                    }
                }
                else {
                    var ch = document.getElementById("rptatmstop_ctl" + i + "_chklist_" + day + "");

                    if (ch != null) {

                        if (chmon.checked == true) {
                            ch.checked = true;
                        }
                        else {
                            ch.checked = false;
                        }
                    }
                }
            }
        }
	
    </script>

</head>
<body bottommargin="0" topmargin="0" leftmargin="0" rightmargin="0">
    <form id="form1" runat="server">
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td valign="middle">
                <asp:Panel ID="pnl" runat="server">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="6">
                                <asp:Label ID="lbltitle" runat="server"></asp:Label>
                                <input id="hdncnt" runat="server" type="hidden" />
                                <input id="hdnobjStrScript" runat="server" type="hidden" />
                                <input id="hdnobjStrAccessid" runat="server" type="hidden" />
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="100%" colspan="6">
                                <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                    <tr>
                                        <td valign="top" align="left">
                                            <span class="normalTextSmallerBold">Branch :</span>
                                        </td>
                                        <td valign="top" align="left">
                                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                            <asp:Label ID="lblbranchid" Visible="false" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                            <asp:Label ID="lbldayno" Visible="false" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                            <asp:Label ID="lblruntype" Visible="false" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                        </td>
                                        <td valign="top" align="left">
                                            <span class="normalTextSmallerBold">Run No :</span>
                                        </td>
                                        <td valign="top" align="left">
                                            <asp:Label ID="lblrno" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                            <asp:Label ID="lblrouteid" Visible="false" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                        </td>
                                        <td valign="top" align="left">
                                            <span class="normalTextSmallerBold">AtmOfficer1 :</span>
                                        </td>
                                        <td valign="top" align="left">
                                            <asp:Label ID="lbloff1" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                        </td>
                                        <td valign="top" align="left">
                                            <span class="normalTextSmallerBold">AtmOfficer2 :</span>
                                        </td>
                                        <td valign="top" align="left">
                                            <asp:Label ID="lbloff2" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="3">
                                <asp:Label ID="Label4" Text="Please Select atleast one ATM/STOP" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="center" colspan="3">
                                <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                    <tr>
                                        <td valign="top" width="15%">
                                        </td>
                                        <td valign="top" width="15%">
                                        </td>
                                        <td valign="top" width="25%">
                                        </td>
                                        <td valign="top" width="45%">
                                            <asp:CheckBoxList ID="chkdayall" runat="server" CssClass="normalTextSmallerBold"
                                                RepeatColumns="7" RepeatDirection="Horizontal">
                                                <asp:ListItem Text="MON" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="TUE" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="WED" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="THU" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="FRI" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="SAT" Value="6"></asp:ListItem>
                                                <asp:ListItem Text="SUN" Value="7"></asp:ListItem>
                                            </asp:CheckBoxList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" colspan="2">
                                <asp:Repeater ID="rptatmstop" runat="server">
                                    <HeaderTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                            <tr>
                                                <td align="left" width="15%">
                                                    <asp:CheckBox ID="chkall" runat="server" ToolTip="Select All" onclick="javascript:SelectAll(this.checked,this.id,'chkatm');" />
                                                    &nbsp;
                                                    <asp:Label ID="lbl1" runat="server" CssClass="normalTextSmallerBold" Text="ATM/STOP"></asp:Label>
                                                </td>
                                                <td width="15%" align="center">
                                                    <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Arrival Time"></asp:Label>
                                                </td>
                                                <td valign="top" width="25%" align="left">
                                                    <asp:Label ID="Label2" runat="server" CssClass="normalTextSmallerBold" Text="Service Type"></asp:Label>
                                                </td>
                                                <td valign="top" width="45%" align="center">
                                                    <asp:Label ID="Label6" runat="server" CssClass="normalTextSmallerBold" Text="Day"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                            <tr>
                                                <td align="left" width="15%">
                                                    <asp:CheckBox ID="chkatm" runat="server" />
                                                    &nbsp;
                                                    <asp:Label ID="lblatmno" runat="server" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'></asp:Label>
                                                    <asp:Label ID="lblatmid" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "atmid")%>'></asp:Label>
                                                    <asp:Label ID="lblflg" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "flg")%>'></asp:Label>
                                                    <asp:Label ID="lblservicetypeid" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "servicetypeid")%>'></asp:Label>
                                                </td>
                                                <td width="15%" align="center">
                                                    <asp:Label ID="lblartime" runat="server" CssClass="normalTextSmaller" Text='<%# ConvertFormatTime(DataBinder.Eval(Container.DataItem, "arrivaltime"))%>'></asp:Label>
                                                </td>
                                                <td valign="top" width="25%" align="left">
                                                    <asp:Label ID="Label5" runat="server" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "servicetype")%>'></asp:Label>
                                                </td>
                                                <td valign="top" width="45%">
                                                    <asp:CheckBoxList ID="chklist" CssClass="normalTextSmaller" runat="server" RepeatDirection="Horizontal"
                                                        RepeatColumns="7">
                                                    </asp:CheckBoxList>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                        <tr>
                            <td class="tableHeaderText" valign="top" align="left" bgcolor="#117fc0" colspan="3">
                                <asp:Label ID="Label3" Text="Transfer to" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Route No :<font color="red">*<b></b></font></span>
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlrouteno" runat="server" CssClass="fr2" DataTextField="routeno"
                                    DataValueField="routeid" AutoPostBack="true">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">Run No :<font color="red">*<b></b></font></span>
                            </td>
                            <td valign="top">
                                <asp:Repeater ID="rptrunno" runat="server">
                                    <HeaderTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                            <tr>
                                                <td align="left" width="25%">
                                                    <asp:CheckBox ID="chkallrun" runat="server" ToolTip="Select All" onclick="javascript:SelectAll(this.checked,this.id,'chkrun');" />
                                                    &nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lbl1" runat="server" CssClass="normalTextSmallerBold" Text="Run No"></asp:Label>
                                                </td>
                                                <td align="left" width="25%">
                                                    <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Status"></asp:Label>
                                                </td>
                                                <td valign="top" width="50%">
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                            <tr>
                                                <td align="left" width="25%">
                                                    <asp:CheckBox ID="chkrun" runat="server" />
                                                    &nbsp;
                                                    <asp:Label ID="lblrunno" runat="server" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "runno")%>'></asp:Label>
                                                    <asp:Label ID="lblmrid" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "masterrunid")%>'></asp:Label>
                                                    <asp:Label ID="lblrouteid" runat="server" Visible="false" CssClass="normalTextSmaller"
                                                        Text='<%# DataBinder.Eval(Container.DataItem, "routeid")%>'></asp:Label>
                                                </td>
                                                <td align="left" width="25%">
                                                    <asp:Label ID="Label1" runat="server" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "status")%>'></asp:Label>
                                                </td>
                                                <td valign="top" width="50%">
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                            </td>
                            <td class="normalTextSmaller">
                                <asp:Label ID="lblmessage" runat="server" ForeColor="red" EnableViewState="false"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">
                            </td>
                            <td>
                                <input id="lbsubmit" runat="server" type="submit" value="Submit" accesskey="S" />
                                <input id="lbclose" runat="server" type="button" onclick="window.close();" value="Exit"
                                    accesskey="E" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Label ID="lblrtclose" runat="server" Font-Bold="true" ForeColor="red" Visible="false"></asp:Label>
                <br />
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Exit: <b>ALT+E</b></span>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
