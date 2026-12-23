<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.rslist" CodeFile="rslist.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>

<%@ Register Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajax" %>  
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Route Sheet<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Route Sheet Data Entry</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">

function OpenWindow1(flg,did,daid)
{
    window.open("../DR/AtmTransfer.aspx?flg1=2&flg=" + flg + "&did=" + did + "&daid=" + daid + "&isFinalized=1", '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=500;');
    return false;
}

        function OpenImeiEdit(dailyrunid, imei) {
            window.open("../DR/ImeiEdit.aspx?DailyRunid=" + dailyrunid + "&isIMEINoChanged=" + imei, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=900,height=500;');
            return false;
        }





function openflmcalldetailswindow(id)
{
    window.open("../DR/HolidayRunAtmTransfer.aspx?id=" + id, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=500;');
    return false;
}//function OpenDataEntryWindow(did,br) {
//    window.open("../hr/edithrdetail.aspx?flg=2&chg=0&id=" + did + "&br=" + br, '', 'top=50,left=10,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1000,height=600;');
//    return false;
//}


function OpenDataEntryWindow(did, br) {
    var width = 400;
    var height = 300;
    var left = parseInt((screen.availWidth / 2) - (width / 2));
    var top = parseInt((screen.availHeight / 2) - (height / 2));
    window.open("../hr/edithrdetail.aspx?flg=2&chg=0&id=" + did + "&br=" + br, '', 'top=' + top + ',left=' + left + ',toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1000,height=600;');
    return false;
}


    function GetConfirmClose()
	{    	    
		if (confirm("Do you want to Close Routesheet ?")==true)
			return true;
		else 
	     	return false;
	}
	
    </script>
    <%--<div>
     <asp:HiddenField ID="hdpopup" runat="server" />   

     <ajax:ModalPopupExtender ID="CompletePanel_ModalPopupExtender"
        runat="server"  DynamicServicePath="" 
        Enabled="True" PopupControlID="CompletePanel" TargetControlID="hdpopup" >
    </ajax:ModalPopupExtender>
    <asp:Panel id="CompletePanel" runat="server" Width="500px" CssClass="ModalPopup">
    <div >
        <div style="padding: 6px; font-size: 12px; font-weight: bold;">No ATM or Stops are Assigned. Do You want to Still Close Route ? </div>
        <div style="padding: 5px; vertical-align: bottom;" align="right">
        
             <asp:ImageButton ID="btnOK"  runat="server" ImageUrl="~/Images/btnyes.jpg" />&nbsp;
             <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="~/Images/btnNo.jpg" />
        </div>
        </div>
    </asp:Panel>
    </div>--%>

    <asp:HiddenField ID="hiddenpopup" runat="server" />
  <asp:HiddenField ID="hiddenAlert" runat="server" />
    <div id="dialogPanel" title="Alert">
        <ajax:ModalPopupExtender ID="AlertMessagebox" runat="server" TargetControlID="hiddenAlert"
            PopupControlID="pnlAlert">
        </ajax:ModalPopupExtender>
        <asp:Panel ID="pnlAlert" runat="server" BackColor="#eeeeee" Height="112px" Width="600px"
            Style="display: none; margin-top: -30%; margin-left: 530px;">
            <table width="100%" style="border: Solid 2px #117fc0; width: 100%; height: 100%"
                cellpadding="0" cellspacing="0">
                <tr style="background-color: #0066cc; background-image: url(~/Images/header.gif)">
                    <td colspan="2" style="height: 10%; color: Black; font-weight: bold; padding: 3px;
                        font-size: medium; font-family: Calibri" align="Left">
                        <b>Alert</b>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="left" style="padding: 5px; font-family: Calibri">
                        <div>
                            <p>Route Sheet Amount entries, you are returning / reporting</p> <br />
                            <p><asp:Label ID="Label2" runat="server" Style="font-size: 16px; font-weight: bold;
                                    color: Red; text-align:center;" width="100%" ></asp:Label><%--Convert.ToString(CashRepVault / 100000.0)--%></p> <br />
                            <p>to your Vault Officer. You cannot report any negative balance to anybody.</p> <br />
                            <span>Please check the following :-</span> <br />
                            <span>a. Ensure that all the required amounts are entered in the Liability Amount</span> <br />
                            <span>b. Ensure that you have not missed any stop entries of Cash Withdrawals or Cash Pickups</span> <br />
                            <span>c. Ensure that entered amounts in In and Out is recorded properly and accurately.</span>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td align="right" style="padding-right: 1px;">
                        <asp:ImageButton ID="imgbtnOk" runat="server" ImageUrl="~/Images/okbutton.gif" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <div id="ConfirmationMessageBoxPanel" > 
        <ajax:ModalPopupExtender ID="ConfirmationMessageBox" runat="server" TargetControlID="hiddenpopup" 
            PopupControlID="pnlpopup" >
        </ajax:ModalPopupExtender>
             
        <asp:Panel ID="pnlpopup" runat="server" BackColor="#eeeeee" Height="112px" Width="400px" Style="display: none; margin-top:-30%; margin-left:530px;">
            
            <table width="100%" style="border: Solid 2px #117fc0; width: 100%; height: 100%"
                cellpadding="0" cellspacing="0">
                <tr style=" background-color:#0066cc; background-image: url(~/Images/header.gif)">
                    <td colspan="2" style="height: 10%; color: Black; font-weight: bold; padding: 3px; font-size: medium ;
                        font-family: Calibri" align="Left">
                        <b>Confirmation</b>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="left" style="padding: 5px; font-family: Calibri">
                         <asp:Label ID="Label1" runat="server" >No ATMs or Stops are in this Route.<br /> Do You want to cancel this Route ? </asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td align="right" style="padding-right: 1px;">
                        <asp:ImageButton ID="btnYes" runat="server" ImageUrl="~/Images/btnyes.jpg" />
                        <asp:ImageButton ID="btnNo" runat="server" ImageUrl="~/Images/btnNo.jpg" />
                    </td>
                </tr>
               
            </table>
           
        </asp:Panel>

    </div> 

    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../../images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Run Date</td>
                        <td class="smlheading" valign="top" width="10%">
                            Run No</td>
                        <td class="smlheading" valign="top" width="8%">
                            Day
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Route
                        </td>
                        <td class="smlheading" valign="top" width="8%">
                            Shift
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Branch</td>
                        <td class="smlheading" valign="top" width="10%">
                            Run Type</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="rundate" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtrunno" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox></td>
                        <td valign="top">
                            <%--<asp:TextBox ID="txtday" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>--%>
                            <asp:DropDownList ID="ddlday" runat="server" CssClass="fr2" Width="80px">
                                <asp:ListItem>--Select--</asp:ListItem>
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                                <asp:ListItem>3</asp:ListItem>
                                <asp:ListItem>4</asp:ListItem>
                                <asp:ListItem>5</asp:ListItem>
                                <asp:ListItem>6</asp:ListItem>
                                <asp:ListItem>7</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                        <td valign="top">
                            <asp:TextBox ID="txtroute" runat="server" CssClass="fr2" Width="40px"></asp:TextBox></td>
                        <td valign="top">
                            <%--<asp:TextBox ID="txtshift" runat="server" CssClass="fr2" Width="40px"></asp:TextBox>--%>
                            <asp:DropDownList ID="ddlshift" runat="server" CssClass="fr2" Width="80px">
                                <asp:ListItem>--Select--</asp:ListItem>
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                            </asp:DropDownList>
                            </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlruntype" runat="server" CssClass="fr2" DataTextField="runtype"
                                DataValueField="runtypecode">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="../../images/0x0.gif" border="0" height="1"></td>
            </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="../../images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgatm" DataKeyField="dailyrunid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="16%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle Width="16%" CssClass="grid-edit-column"></ItemStyle> 
                            <ItemTemplate>
                                <asp:Label ID="lbldailyrunid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunid")%>'>
                                </asp:Label>
                                <asp:Label ID="LblIsHistoricalRun" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.isHistoricalrun")%>'>
                                </asp:Label>
                                <asp:HyperLink ID="hlrs" Visible="false" AccessKey="E" runat="server" ImageUrl="../../images/icon-floppy.gif"></asp:HyperLink>
                                <asp:HyperLink ID="hledit" AccessKey="E" runat="server" ImageUrl="../../images/icon-pencil.gif"
                                    Visible='<%# Session("IsEditAllowed")%>'></asp:HyperLink>
                                <asp:HyperLink ID="hlreasign" AccessKey="E" runat="server" ImageUrl="../../images/engineers.GIF"
                                    Visible='<%# Session("IsAssignAtmOffAllowed")%>'></asp:HyperLink>
                                <asp:ImageButton ID="hlplus" CommandName="Addcall" runat="server" ImageUrl="../../images/plus.gif"
                                     ToolTip="RouteSheet Details" AlternateText="RouteSheet Details" Visible='<%# Session("IsEditAllowed") %>'></asp:ImageButton>
                                <asp:ImageButton ID="ibprint" Visible="False" ImageUrl=" ../../Images/barcode.gif"
                                    runat="server"></asp:ImageButton>
                                <asp:ImageButton ID="ibedit" ToolTip= "Close RouteSheet" CommandName="Complete" runat="server" AlternateText="Close RouteSheet"
                                    ImageUrl="../../images/doorin1.gif" Visible='<%# Session("IsCloseRouteAllowed")%>'>
                                </asp:ImageButton>
                                <asp:ImageButton ID="ibtransfer" ToolTip="ATM/Stop Transfer" CommandName="Transfer" runat="server" AlternateText="ATM/Stop Transfer"
                                    ImageUrl="~/Images/action_forward.gif" Visible='<%# Session("IsAtmTransfer")%>'>
                                </asp:ImageButton>
                                 <asp:ImageButton   ID="ImeiEdit" ToolTip="Reassign device" CommandName="Transfer" runat="server" AlternateText="Add IEMI Device" style="height:20px; width:30px;"
                                                  ImageUrl="~/Images/Imei_Edit.png"  Visible='<%# Session("ROUTEIMEI")%>'>  
                                 </asp:ImageButton>
                                <asp:HiddenField ID="hdnisIMEINoChanged" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.isIMEINoChanged")%>' />
                            </ItemTemplate>

                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrd" runat="server" Text='Run Date' CommandArgument="ibrd" CommandName="rundate"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrd" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibrd" CommandName="rundate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="15%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbvehicle" runat="server" Text='Branch' CommandArgument="ibvehicle"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvehicle" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibvehicle" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblvehicle" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>' Visible="True" />
                                <asp:Label ID="lblBranchid"  Visible = "false" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchid")%>'></asp:Label>
                                <asp:Label ID="lblvehicleid"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.vehicleid")%>' Visible="false" />
                            <asp:Label ID="lblRouteID"  runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.routeid")%>' Visible="false" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="7%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbrunno" runat="server" Text='Run No' CommandArgument="ibrunno"
                                    CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrunno" runat="server" AlternateText="Sort" ImageUrl="../../Images/up.gif"
                                    Visible="false" CommandArgument="ibrunno" CommandName="runno" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblisclose" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isclose")%>'
                                    Visible="False" />
                                <asp:Label ID="lblatmoff" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmofficer1empid")%>'
                                    Visible="false" />
                                <asp:Label ID="lblrunno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                         <asp:TemplateColumn >
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="LkHt" runat="server" Text='Daily Run' CommandArgument="ibst" CommandName="isHistoricalrun"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibHt" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="isHistoricalrun" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="LblHistRunStatus" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.isHistoricalrun")%>'
                                    Visible="false" />--%>
                                <asp:Label ID="LblHistRun" CssClass="normalTextSmaller" runat="server" Visible="True"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                         <asp:TemplateColumn >
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="10%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="LkRunType" runat="server" Text='Run Type' CommandArgument="ibst" CommandName="runtypeid"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibRunType" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="runtypeid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblRunTypeId" CssClass="normalTextSmaller" runat="server" Visible="false"
                                Text='<%# DataBinder.Eval(Container, "DataItem.runtypeid")%>'/>
                                <asp:Label ID="LblRunType" CssClass="normalTextSmaller" runat="server" Visible="True"></asp:Label>
                                <asp:Label runat="server" ID="lblisdcv" Visible="false" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.IsDCVRouteid") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbst" runat="server" Text='St Time' CommandArgument="ibst" CommandName="starttime"
                                    OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibst" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibst" CommandName="starttime" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblst" CssClass="normalTextSmaller" runat="server" Text='<%# ConvertFormatTime(DataBinder.Eval(Container, "DataItem.starttime"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbedt" runat="server" Text='Ed Time' CommandArgument="ibedt"
                                    CommandName="endtime" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibedt" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibedt" CommandName="endtime" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbledt" CssClass="normalTextSmaller" runat="server" Text='<%# ConvertFormatTime(DataBinder.Eval(Container, "DataItem.endtime"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="18%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmoff1" runat="server" Text='Atm Off1' CommandArgument="ibatmoff1"
                                    CommandName="fname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmoff1" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmoff1" CommandName="fname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmoff1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.fname")%> '
                                    Visible="True" />
                                <asp:Label ID="lblatmoff1_" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.lname")%> '
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="18%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="18%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmoff2" runat="server" Text='Atm Off2' CommandArgument="ibatmoff2"
                                    CommandName="atmoff2fname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmoff2" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="ibatmoff2" CommandName="atmoff2fname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmoff2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmoff2fname")%>'
                                    Visible="True" />
                                <asp:Label ID="lblatmoff2_" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmoff2lname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" width="100%">
                <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td align="left"colspan="2" width="100%">
               <%-- <!--#Include virtual="../../includes/hotkeylist.inc"-->--%>               
               <span class="normalTextSmaller"><font color="red"><b>*</b></font>Search : <b>ALT+S </b></span>&nbsp;      
               
               
            </td>
        </tr>
    </table>
    
</asp:Content>
