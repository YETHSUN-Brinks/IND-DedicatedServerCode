<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.adddr" CodeFile="adddr.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Daily run&nbsp;</font>
    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;Create Daily Run</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language="javascript">
<!--
        function cancelme(pageurl) {
            window.location.href = pageurl;
        }

        function Massage(a, msg) {
            if (!a) {
                alert("Please Select " + msg);
                return false;
            }
            return true;
        }

        function openwindow() {
            window.open("TodaysRoute.aspx", '', 'top=200,left=200,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=750,height=500;')
        }
        ///function checksubmit(){
        //	
        //		if (document.all.ctl00_CPH2_rdalltype_0.checked == true){		
        //		//Validation For Branch Wise Branch			
        //			var checkbox_choice = false;	
        //			for(i=0; i<document.all.ctl00_CPH2_countbranch.value; i++){				
        //				if(eval("document.all.ctl00_CPH2_ckbranch_"+i+".checked")){
        //					checkbox_choice =true;
        //				}
        //			}
        //			if(Massage(checkbox_choice," Branch")==false){
        //				return false;
        //			}					
        //		//Validation For Branch Wise Shift
        //			var checkbox_choice = false;	
        //			for(i=0; i<document.all.ctl00_CPH2_countbranchshift.value; i++){				
        //				if(eval("document.all.ctl00_CPH2_branchshift_"+i+".checked")){					
        //					checkbox_choice =true;
        //				}
        //			}	
        //			if(Massage(checkbox_choice," Shift")==false){
        //					return false;
        //				}
        //				return true;
        //		}








        //}
	
//-->
    </script>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td bgcolor="#8caee1">
                <asp:RadioButtonList AutoPostBack="True" ID="rdalltype" runat="server" RepeatDirection="Horizontal"
                    CssClass="tableHeaderText">
                    <asp:ListItem Value="1">Branch Wise Daily Run&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                    <asp:ListItem Value="2">Route Wise Daily Run&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                </asp:RadioButtonList>
            </td>
            <td bgcolor="#8caee1" align="left">
                <asp:HyperLink runat="server" NavigateUrl="~/Run/DR/branchlist.aspx" ForeColor="white"
                    Text="Branch not in Master Run" Font-Bold="true"></asp:HyperLink>&nbsp;&nbsp;
            </td>
        </tr>
    </table>
    <asp:Panel runat="server" ID="bwdr">
        <table cellspacing="0" cellpadding="0" width="100%" border="0">
            <tr>
                <td style="width: 152px" valign="top">
                    <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px">
                    <asp:CheckBoxList ID="ckbranch" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="5" DataValueField="branchid" DataTextField="branchname">
                    </asp:CheckBoxList>
                </td>
                <td>
                    <asp:CheckBox ID="ckbrall" onclick="javascript:return SelectAll(this.checked,this.id,'ckbranch');"
                        runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
                </td>
            </tr>
            <tr>
                <td>
                    <span class="normalTextSmallerBold">Shift. <font color="red"><b>*</b></font></span>
                </td>
                <td bgcolor="#eeeeee">
                    <asp:CheckBoxList class="normalTextSmaller" ID="branchshift" runat="server" RepeatDirection="Horizontal"
                        RepeatColumns="4" DataValueField="shiftno" DataTextField="shiftname">
                    </asp:CheckBoxList>
                    <input id="countbranch" type="hidden" name="countbranch" runat="server">
                    <input id="countbranchshift" type="hidden" name="countbranchshift" runat="server">
                </td>
                <td bgcolor="#eeeeee">
                    <asp:CheckBox ID="ckshiftall" onclick="javascript:return SelectAll(this.checked,this.id,'branchshift');"
                        runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel runat="server" ID="rwdr">
        <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
                <td style="width: 152px" valign="top">
                    <span class="normalTextSmallerBold">Route Type <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px" bgcolor="#eeeeee">
                    <asp:RadioButtonList AutoPostBack="True" ID="rdblRouteType" runat="server" RepeatDirection="Horizontal"
                        CssClass="normalTextSmaller">
                        <asp:ListItem Value="1">Daily Route&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                        <asp:ListItem Value="2">Flm Route&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                        <asp:ListItem Value="3">Hoilday Route&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td valign="top" style="height: 50px" bgcolor="#eeeeee">
                &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                
            </tr>
            
            <tr>
                <td style="width: 152px" valign="top">
                    <span class="normalTextSmallerBold">Branch<font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px">
                    <asp:RadioButtonList ID="routebranch" runat="server" CssClass="normalTextSmaller"
                        RepeatDirection="Horizontal" RepeatColumns="5" DataValueField="branchid" DataTextField="branchname"
                        AutoPostBack="true">
                    </asp:RadioButtonList>
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td style="width: 152px; height: 29px">
                    <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px; height: 29px" bgcolor="#eeeeee">
                    <asp:RadioButtonList ID="shifts" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        AutoPostBack="True" DataValueField="shiftno" DataTextField="shiftname">
                    </asp:RadioButtonList>
                </td>
                <td style="height: 29px" bgcolor="#eeeeee">
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
            </tr>
            
            <tr>
                <td style="width: 152px; height: 29px">
                    <div id="divFlmTxt" runat="server" visible="false">
                        <span class="normalTextSmallerBold">Route Day <font color="red"><b>*</b></font></span>
                    </div>
                </td>
                <td style="width: 539px; height: 29px" bgcolor="#eeeeee">
                    <div id="divFlmRdbl" runat="server" visible="false">
                        <asp:RadioButtonList AutoPostBack="True" ID="rdblRouteDay" runat="server" RepeatDirection="Horizontal"
                            CssClass="normalTextSmaller">
                            <asp:ListItem Value="1" Selected="True">Today&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                            <asp:ListItem Value="2">Tomorrow&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </td>
                <td style="height: 29px" bgcolor="#eeeeee">
                    <div id="divFLMsel" runat="server" visible="false">
                        &nbsp;&nbsp;&nbsp;&nbsp;
                    </div>
                </td>
            </tr>
            <tr>
                <td style="width: 152px" valign="top">
                    <span class="normalTextSmallerBold">Route No <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px">
                    <asp:CheckBoxList ID="ckroutno" runat="server" CssClass="normalTextSmaller" RepeatDirection="Horizontal"
                        RepeatColumns="6" DataValueField="routeid" DataTextField="routenonew" name="ckroutno">
                    </asp:CheckBoxList>
                    <input id="countrouter" type="hidden" name="countrouter" runat="server">
                </td>
                <td valign="top">
                    <asp:CheckBox ID="ckrouteall" onclick="javascript:return SelectAll(this.checked,this.id,'ckroutno');"
                        runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Panel runat="server" ID="atmwdr">
        <table cellspacing="0" cellpadding="0" width="100%" border="0">
            <tr>
                <td style="width: 152px">
                    <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px">
                    <asp:RadioButtonList ID="atmbranch" runat="server" CssClass="normalTextSmallerBold"
                        RepeatDirection="Horizontal" AutoPostBack="True" RepeatColumns="4" DataValueField="branchid"
                        DataTextField="branchname">
                    </asp:RadioButtonList>
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td style="width: 152px; height: 29px">
                    <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px; height: 29px" bgcolor="#eeeeee">
                    <asp:RadioButtonList ID="atmshift" runat="server" CssClass="normalTextSmallerBold"
                        RepeatDirection="Horizontal" DataValueField="shiftno" DataTextField="shiftname">
                    </asp:RadioButtonList>
                </td>
                <td bgcolor="#eeeeee">
                </td>
            </tr>
            <tr>
                <td style="width: 152px">
                    <span class="normalTextSmallerBold">Route No <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px">
                    <asp:CheckBoxList ID="atmrouteno" runat="server" CssClass="normalTextSmallerBold"
                        RepeatDirection="Horizontal" AutoPostBack="True" RepeatColumns="6" DataValueField="routeid"
                        DataTextField="routeno">
                    </asp:CheckBoxList>
                    <input id="counteratm" name="counteratm" runat="server">
                </td>
                <td valign="top">
                    <asp:CheckBox ID="atmall" onclick="javascript:return SelectAll(this.checked,this.id,'atmrouteno');"
                        runat="server" CssClass="normalTextSmallerBold" Text="Select All"></asp:CheckBox>
                </td>
            </tr>
            <tr>
                <td style="width: 152px">
                    <span class="normalTextSmallerBold">Atm No <font color="red"><b>*</b></font></span>
                </td>
                <td style="width: 539px">
                    <asp:CheckBoxList ID="chkatmno" runat="server" CssClass="normalTextSmallerBold" RepeatDirection="Horizontal"
                        RepeatColumns="6" DataValueField="atmid" DataTextField="atmnumber">
                    </asp:CheckBoxList>
                    <input id="counteratmno" type="hidden" name="counteratmno" runat="server">
                </td>
                <td valign="top">
                    <asp:CheckBox ID="chkatmnoall" onclick="javascript:return SelectAll(this.checked,this.id,'chkatmno');"
                        runat="server" CssClass="normalTextSmallerBold" Text="Select All" Visible="False">
                    </asp:CheckBox>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <br>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td style="width: 128px" valign="top">
                <span class="normalTextSmallerBold"><font color="red"><b></b></font>Pending Route</span>
            </td>
            <td width="539" colspan="2">
                <table border="0">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                            <asp:Label ID="Label4" runat="server" Text="BranchWise Pending Route"></asp:Label>
                        </td>
                        <td class="tableHeaderText" align="left" colspan="3">
                            &nbsp;&nbsp;<asp:HyperLink ID="btnpendingroute" ForeColor="blue" NavigateUrl="#"
                                runat="server" Text="View Todays Generated Routes"></asp:HyperLink>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="50%" bgcolor="#ffffff" colspan="3">
                            <asp:DataGrid ID="dgroutebranch" runat="server" Width="100%" DataKeyField="dailyrunid"
                                HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                                BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                AllowSorting="True" BorderColor="#ffffff">
                                <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                <Columns>
                                    <asp:TemplateColumn HeaderText="RunDate">
                                        <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblrundate" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rundate")%>'
                                                Visible="True" />
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Branch">
                                        <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="Label7" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                                Visible="True" />
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Route">
                                        <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.routeno")%>'
                                                Visible="True" />
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                </Columns>
                            </asp:DataGrid>
                        </td>
                        <td valign="top" align="left" width="50%" bgcolor="#ffffff" colspan="3">
                            <asp:DataGrid ID="dgnowroute" runat="server" Width="100%" DataKeyField="dailyrunid"
                                HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                                BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                                AllowSorting="True" BorderColor="#ffffff">
                                <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                <Columns>
                                    <asp:TemplateColumn HeaderText="RunDate">
                                        <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblrundate1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.rundate")%>'
                                                Visible="True" />
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Branch">
                                        <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>'
                                                Visible="True" />
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Route">
                                        <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.routeno")%>'
                                                Visible="True" />
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                </Columns>
                            </asp:DataGrid>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td width="20%">
                <span class="normalTextSmallerBold">Run Date</span>
            </td>
            <td colspan="2" bgcolor="#eeeeee">
                <asp:TextBox ID="txtrundate" runat="server" CssClass="fr2" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                <span class="normalTextSmallerBold">Created By</span>
            </td>
            <td colspan="2">
                <asp:TextBox ID="txtcrby" runat="server" CssClass="fr2" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td>
                <span class="normalTextSmallerBold">Created On</span>
            </td>
            <td colspan="2" bgcolor="#eeeeee">
                <asp:TextBox ID="txtcron" runat="server" CssClass="fr2" Enabled="False"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td colspan="3">
            </td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;</p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="20%">
                        </td>
                        <td width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit Run" name="lbsubmit"
                                runat="server">
                        </td>
                        <td width="10%">
                            <input id="lbsubfinal" accesskey="f" type="submit" value="Submit & Finalize Run"
                                name="lbsubmit" runat="server">
                        </td>
                        <td>
                            <asp:Label ID="lblflag" runat="server"></asp:Label>
                        </td>
                        <td width="7%">
                            <input id="lbSave" accesskey="e" visible="false" runat="server" type="submit" value="Submit Run &amp; Exit"
                                name="lbSave">
                        </td>
                        <td width="73%" align="left">
                            <input id="btnclose" accesskey="c" type="button" value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table>
        <tr>
            <td>
                &nbsp;
            </td>
            <td class="normalTextSmaller" style="width: 567px">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td style="width: 567px" valign="top" colspan="3">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td align="center" width="100%" colspan="4">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
