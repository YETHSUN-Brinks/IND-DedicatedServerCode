<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.terminateemployee"
    MasterPageFile="~/MPBASSMain.master" CodeFile="terminateemployees.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Employee Master<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Terminate Employee</font></asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

    <script language="javascript" type="text/javascript">

function getDateTimeValidation(ObjFirstDt,ObjSecDt,objMsg)
{	
	//alert(ObjFirstDt.value +"::"+ ObjFirstTm.value +"::"+ ObjSecDt.value +"::"+ObjSecTm.value)
	if((ObjFirstDt.value != "")  && (ObjSecDt.value != "")){		
		var objDate=ObjFirstDt.value;					
		//var objtime=ObjFirstTm.value;						
		var objsDate=objDate.split('/');
		//var objsTime=objtime.split(':');
		var objmyDate=new Date(objsDate[2],(objsDate[1]-1),objsDate[0])			
		//objmyDate.setHours(objsTime[0],objsTime[1]);
		var txtDate=ObjSecDt.value;
		//var txttime=ObjSecTm.value;
		var sDate=txtDate.split('/');
		//var sTime=txttime.split(':');
		var myDate=new Date(sDate[2],(sDate[1]-1),sDate[0])			
		//myDate.setHours(sTime[0],sTime[1]);	
					//alert(myDate +" < "+ objmyDate)
		if (myDate < objmyDate)
		{
			alert(objMsg);
			//ObjSecTm.focus();
			return false;
		}		
	}
	
	if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		return true;
}


    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Employee Roll Type</span></td>
            <td valign="top">
                <asp:Label ID="lblEmpRollType" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Agency</span></td>
            <td valign="top">
                <asp:Label ID="lblAgency" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch</span></td>
            <td valign="top">
                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Employee Code</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lblemployeecode" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">First Name</span>
            </td>
            <td valign="top">
                <asp:Label ID="lblfname" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Last Name</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lbllname" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Designation</span>
            </td>
            <td valign="top">
                <asp:Label ID="lbldesig" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%" style="height: 9px">
                <span class="normalTextSmallerBold">Sub Designation</span>
            </td>
            <td valign="top" bgcolor="#eeeeee" style="height: 9px">
                <asp:Label ID="lblsubdesig" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Status</span></td>
            <td valign="top">
                <asp:Label ID="lblstatus" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Personal Telephone No</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lblpersonalno" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
            <tr>
                <td valign="top" align="left" width="25%">
                    <asp:Label ID="Label1" runat="server" CssClass="normalTextSmallerBold" Text="Date of Join"></asp:Label></td>
                <td valign="top">
                    <asp:Label ID="lbldateofjoin" runat="server" CssClass="normalTextSmaller"></asp:Label>
                    <input type="hidden" runat="server" id="hdn" />
                </td>
            </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Date of Birth"></asp:Label></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lbldateofbirth" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top">
                <asp:Label ID="lblremarks" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label ID="lblmodifiedby1" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:Label ID="lblmodifiedon1" runat="server" CssClass="normalTextSmaller"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Reject Reason <font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlrejectreason" runat="server" CssClass="fr2" DataValueField="rejectedreasonid"
                    DataTextField="rejectedreason">
                </asp:DropDownList>
                <asp:RangeValidator ControlToValidate="ddlrejectreason" CssClass="normalTextSmaller"
                    Display="Dynamic" EnableClientScript="True" ErrorMessage="Please Select Reject Reason"
                    runat="server" MaximumValue="99999" MinimumValue="1" ID="RangeValidator1"></asp:RangeValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="Label2" runat="server" CssClass="normalTextSmallerBold" Text="Date of Leaving"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtdateoftermination" CssClass="fr2" runat="server" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator5" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter Date of Termination" ControlToValidate="txtdateoftermination"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Date of Termination Ex. 01/02/2005"
                        ControlToValidate="txtdateoftermination" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtterminationremarks" runat="server" TextMode="MultiLine" MaxLength="250"
                    CssClass="fr2" Rows='4' Width='320'></asp:TextBox>
            </td>
        </tr>
        <asp:Panel ID="pnlecall" runat="server" Visible="false">
            <tr>
                <td width="100%" colspan="2">
                    <font size="2" color="red"><b>eCall Pending Calls:-</b></font>
                </td>
            </tr>
            <tr height="10px">
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <asp:DataGrid ID="dgecall" DataKeyField="flmcallid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="true"
                        BorderColor="#ffffff" AllowPaging="true">
                        <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label runat="server" ID="lblatmnumber1" Text="Atm Number"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblatmnumber" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblcustomernumber1" runat="server" Text="Customer Number"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustomernumber" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "custatmnumber")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="25%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="25%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblnotifytime1" runat="server" Text="Notify Time"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblnotifytime" CssClass="normalTextSmaller" Text='&nbsp;<%# getdate(DataBinder.Eval(Container.DataItem, "notifytime"))%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbldispatchtime1" runat="server" Text="Dispatch Time"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldispatchtime" CssClass="normalTextSmaller" Text='&nbsp;<%# getdate(DataBinder.Eval(Container.DataItem, "dispatchtime"))%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblstatusname1" runat="server" Text="Status Name"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstatusname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statusname")%>'
                                        runat="server" />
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
        </asp:Panel>
        <asp:Panel ID="pnleroute" runat="server" Visible="false">
            <tr>
                <td width="100%" colspan="2">
                    <font size="2" color="red"><b>eRoute Pending Calls:-</b></font>
                </td>
            </tr>
            <tr height="10px">
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <asp:DataGrid ID="dgeroute" DataKeyField="stopname" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="true"
                        BorderColor="#ffffff" AllowPaging="true">
                        <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label runat="server" ID="lblrundate1" Text="Run Date"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrundate" CssClass="normalTextSmaller" Text='&nbsp;<%# getdate(DataBinder.Eval(Container.DataItem, "rundate"))%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblrunno1" runat="server" Text="Run No"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrunno" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "runno")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblstopname1" runat="server" Text="Stop Name"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="35%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="35%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblservicetype1" runat="server" Text="Service Type"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblservicetype" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetype")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="20%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="20%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblstatusname2" runat="server" Text="Status Name"></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstatusname3" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statusname")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                        </Columns>
                    </asp:DataGrid>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" width="100%">
                    <BA:PagePosition ID="PagePosition1" Visible="True" runat="server" />
                </td>
            </tr>
        </asp:Panel>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Vendor Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Product Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="s" onclick="return lbsubmit_onclick()">
                            <input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server"
                                accesskey="e">
                            <asp:Button ID="lbapprove" Text='Approve' Visible="false" runat="server"></asp:Button>
                            <asp:Button ID="lbapprovee" Text='Approve &amp; Exit' Visible="false" runat="server">
                            </asp:Button>
                            <asp:Button ID="btnreject" Text="Reject" runat="server" Visible="false"></asp:Button>
                            <input type="button" value="Cancel" runat="server" accesskey="c" id="btnclose" name="btnclose">
                    </tr>
                    <tr>
                        <td width="25%">
                            &nbsp;
                        </td>
                        <td>
                            <asp:Button ID="btnapprovemr" Text="Approve &amp; Update MR" runat="server" Visible="false"></asp:Button>
                            <asp:Button ID="btnmr" Text="Move To Update MR" runat="server" Visible="false"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label></td>
        </tr>
    </table>
</asp:Content>
