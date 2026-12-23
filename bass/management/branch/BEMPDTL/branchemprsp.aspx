<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.branchemprsp" MasterPageFile="~/MPBASSMain.master" CodeFile="branchemprsp.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Master<img alt="" hspace="0"
                    src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;RSP/Nick Name Allocation</font>

</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">


    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
        </tr>

        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="5%">Code</td>
                        <td class="smlheading" valign="top" width="18%">Employee Name</td>
                        <td class="smlheading" valign="top" width="8%">MH RspID</td>
                        <td class="smlheading" valign="top" width="8%">SNG RspID</td>
                        <td class="smlheading" valign="top" width="8%">Manual RspID</td>
                        <td class="smlheading" valign="top" width="10%">Nick Name</td>
                        <td class="smlheading" valign="top" width="10%">Branch</td>
                        <td class="smlheading" valign="top" width="05%">MH</td>
                        <td class="smlheading" valign="top" width="05%">SNG</td>
                        <td class="smlheading" valign="top" width="05%">Fixed</td>
			<td class="smlheading" valign="top" width="05%" style="height: 20px">Perto</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="txtempcode" runat="server" Width="40px" CssClass="fr2" MaxLength="10"></asp:TextBox></td>

                        <td valign="top">
                            <asp:TextBox ID="txtfname" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtmh" runat="server" Width="50px" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtsng" runat="server" Width="50px" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtmanual" runat="server" Width="50px" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtnick" runat="server" Width="75px" CssClass="fr2" MaxLength="50"></asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname" DataValueField="branchid"></asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:CheckBox ID="chkmh" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                        </td>
                        <td valign="top">
                            <asp:CheckBox ID="chksng" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                        </td>
                        <td valign="top">
                            <asp:CheckBox ID="chkmanual" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                        </td>
		        <td valign="top">
                            <asp:CheckBox ID="chkperto" CssClass="fr2" AutoPostBack="True" Checked="False" runat="server"></asp:CheckBox>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>

            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgemprsp" DataKeyField="empdetlid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="7%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" NavigateUrl='editbranchemprsp.aspx?flg=1' ImageUrl="../../../images/new.gif" AccessKey="a"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.empdetlid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#Session("IsEditAllowed")%>' ImageUrl="../../../images/icon-pencil.gif" AccessKey="e"></asp:HyperLink>
                                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
                                <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="delete" CausesValidation="False" ID="cmddel"></asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbbranchname" runat="server" Text='Branch Name' CommandArgument="ibbranchname" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibbranchname" CommandName="branchname" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>' runat="server" />
                                <asp:Label ID="hdnbranchname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>' Visible="False" />
                                <asp:Label ID="lblbranchid" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchid") %>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="7%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="7%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbempcode" runat="server" Text='Code' CommandArgument="ibempcode" CommandName="employeecode" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibempcode" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibempcode" CommandName="employeecode" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblempcode" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "employeecode")%>' runat="server" />

                            </ItemTemplate>
                        </asp:TemplateColumn>


                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbfname" runat="server" Text='Employee Name' CommandArgument="ibfname" CommandName="fname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibfname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibfname" CommandName="fname" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblfname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fname")%>' runat="server" />
                                <asp:Label ID="hdnfname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.fname") %>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbemployeecode" runat="server" Text='MH RspID' CommandArgument="ibemployeecode" CommandName="rsp1" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibemployeecode" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibemployeecode" CommandName="rsp1" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblemployeecode" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "rsp1")%>' runat="server" />
                                <asp:Label ID="hdnemployeecode" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.employeecode") %>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbsng" runat="server" Text='SNG RspID' CommandArgument="ibsng" CommandName="snglockno" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibsng" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibsng" CommandName="snglockno" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblsng" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "snglockno")%>' runat="server" />
                                <asp:Label ID="hdnsng" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.snglockno") %>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbmanu" runat="server" Text='Manual RspID' CommandArgument="ibsng" CommandName="manuallockno" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibmanu" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibmanu" CommandName="manuallockno" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblmanu" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "manuallockno")%>' runat="server" />
                                <asp:Label ID="hdnmanu" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.manuallockno") %>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbnick" runat="server" Text='Nick Name' CommandArgument="ibnick" CommandName="nickname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibnick" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false" CommandArgument="ibnick" CommandName="nickname" CausesValidation="False" OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblnick" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "nickname")%>' runat="server" />
                                <asp:Label ID="hdnnick" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.nickname") %>' Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="05%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="05%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" ID="lbbackupkey" Text='BackUpKey' CssClass="normaltextsmallerbold" OnClick="sortme" CommandName="isbackupkey" CommandArgument="ibbackupkey"></asp:LinkButton>
                                <asp:ImageButton runat="server" ID="ibbackupkey" OnClick="sortme" CommandName="isbackupkey" CommandArgument="ibbackupkey" Visible="False"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblbackupkey" Text='<%#DataBinder.Eval(container,"Dataitem.isbackupkey")%>' Visible="false"></asp:Label>
                                <asp:Image runat="server" ID="imgappbackupkey" ImageUrl="../../../Images/approve.GIF" Visible="False"></asp:Image>
                                <asp:Image runat="server" ID="imgregbackupkey" ImageUrl="../../../Images/icon-delete.gif" Visible="False"></asp:Image>
                            </ItemTemplate>
                        </asp:TemplateColumn>





                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="05%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="05%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" ID="lbismhlock" Text='MH Lock' CssClass="normaltextsmallerbold" OnClick="sortme" CommandName="isismhlock" CommandArgument="ibismhlock"></asp:LinkButton>
                                <asp:ImageButton runat="server" ID="ibismhlock" OnClick="sortme" CommandName="isismhlock" CommandArgument="ibismhlock" Visible="False"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblismhlock" Text='<%#DataBinder.Eval(container,"Dataitem.ismhlock")%>' Visible="false"></asp:Label>
                                <%-- <asp:Image Runat=server ID="imgappismhlock"  ImageUrl = "../../../Images/approve.GIF" Visible=False></asp:Image>
												       <asp:Image Runat=server ID ="imgregismhlock" ImageUrl = "../../../Images/icon-delete.gif" Visible=False></asp:Image>--%>
                                <asp:CheckBox ID="chkmhlock1" runat="server" Checked="false" Visible="true" Enabled="false" />

                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="06%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="06%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" ID="lbissnglock" Text='SNG Lock' CssClass="normaltextsmallerbold" OnClick="sortme" CommandName="isissnglock" CommandArgument="ibissnglock"></asp:LinkButton>
                                <asp:ImageButton runat="server" ID="ibissnglock" OnClick="sortme" CommandName="isissnglock" CommandArgument="ibissnglock" Visible="False"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblissnglock" Text='<%#DataBinder.Eval(container,"Dataitem.issnglock")%>' Visible="false"></asp:Label>
                                <asp:CheckBox ID="chksnglock1" runat="server" Checked="false" Visible="true" Enabled="false" />

                            </ItemTemplate>
                        </asp:TemplateColumn>

                          <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="06%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="06%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" ID="lbmanual" Text='Fixed Lock' CssClass="normaltextsmallerbold" OnClick="sortme" CommandName="ismanual" CommandArgument="ibmanual"></asp:LinkButton>
                                <asp:ImageButton runat="server" ID="ibmanual" OnClick="sortme" CommandName="ismanual" CommandArgument="ibmanual" Visible="False"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblmanual" Text='<%#DataBinder.Eval(container,"Dataitem.manual")%>' Visible="false"></asp:Label>
                                <asp:CheckBox ID="chkmanuallock1" runat="server" Checked="false" Visible="true" Enabled="false" />

                            </ItemTemplate>
                        </asp:TemplateColumn>

			  <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="06%" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="06%" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" ID="lbperto" Text='Perto Lock' CssClass="normaltextsmallerbold" OnClick="sortme" CommandName="isperto" CommandArgument="ibperto"></asp:LinkButton>
                                <asp:ImageButton runat="server" ID="ibperto" OnClick="sortme" CommandName="isperto" CommandArgument="ibperto" Visible="False"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblperto" Text='<%#DataBinder.Eval(container,"Dataitem.ispertolock")%>' Visible="false"></asp:Label>
                                <asp:CheckBox ID="chkpertolock" runat="server" Checked="false" Visible="true" Enabled="false" />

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
            <td valign="top" colspan="2">
                <asp:Button runat="server" Visible="false" ID="btnexport" Text="Export" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../../../includes/hotkeylist.inc"-->
            </td>
        </tr>
        <tr>
            <td colspan="2" width="100%">
                <div runat="server" id="atmdiv" visible="false" style="height: 200px; overflow: auto; margin-left: 10px; width: 200px">
                    <asp:DataGrid Width="100%" ID="dgalldata" AutoGenerateColumns="true" runat="server">
                    </asp:DataGrid>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
