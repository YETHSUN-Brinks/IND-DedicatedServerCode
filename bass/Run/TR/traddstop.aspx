<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.traddstop" CodeFile="traddstop.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Daily
                Run&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
                    size="1">&nbsp; Add Stops</font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%">
                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">BRANCH </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Temp Run No </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td>
                <table cellspacing="2" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Customer</td>
                        <td class="smlheading" valign="top" width="15%">
                            Stop Name</td>
                        <td class="smlheading" valign="top" width="15%">
                            Stop ID</td>
                        <td class="smlheading" valign="top" width="15%">
                            Route</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr4" DataValueField="customerid"
                                DataTextField="customername">
                            </asp:DropDownList></td>
                        <td valign="top">
                            <asp:TextBox runat="server" CssClass="fr6" ID="txtsstopname"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox runat="server" CssClass="fr6" ID="txtstopid"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox runat="server" CssClass="fr5" ID="txtrouteno"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtskm" runat="server" CssClass="fr6" Visible="False"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtslocation" runat="server" CssClass="fr6" Visible="False"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtslandmark" runat="server" CssClass="fr6" Visible="False"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtscity" runat="server" CssClass="fr6" Visible="False"></asp:TextBox></td>
                        <td valign="top">
                            <asp:DropDownList runat="server" ID="ddlservicetype" DataValueField="servicetypeid"
                                DataTextField="servicetype" Visible="False">
                            </asp:DropDownList></td>
                        <td>
                            <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" ImageUrl="../../images/search1.gif"
                                AlternateText="Search"></asp:ImageButton></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../images/0x0.gif" border="0"></td>
        </tr>
        <tr width="100%">
            <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                <asp:DataGrid ID="dgstop" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" DataKeyField="stopid" Font-Names="verdana"
                    CellSpacing="0" CellPadding="2" BorderStyle="None" AutoGenerateColumns="False"
                    ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee" Width="100%"
                    AlternatingItemStyle-BackColor="#eeeeee">
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <HeaderTemplate>
                                <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                    runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="cbatm" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="25%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="300" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstopname" runat="server" Text="Stop ID" OnClick="SortMe" CommandArgument="stopname"
                                    CommandName="stopname"></asp:LinkButton>
                                <asp:ImageButton ID="stopname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopname" CausesValidation="False" CommandName="stopname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(container,"DataItem.stopname")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="45%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="300" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Stop Name" OnClick="SortMe" CommandArgument="stopdesc"
                                    CommandName="stopdesc"></asp:LinkButton>
                                <asp:ImageButton ID="stopdesc" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopdesc" CausesValidation="False" CommandName="stopdesc"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.stopdesc")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                       
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Route" OnClick="SortMe" CommandArgument="routeno"
                                    CommandName="routeno" ID="Linkbutton1"></asp:LinkButton>
                                <asp:ImageButton ID="routeno" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="routeno" CausesValidation="False" CommandName="routeno"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.routeno")%>'
                                    CssClass="normaltextsmaller"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Location" OnClick="SortMe" CommandArgument="locationname"
                                    CommandName="locationname"></asp:LinkButton>
                                <asp:ImageButton ID="locationname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="locationname" CausesValidation="False" CommandName="locationname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.locationname")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Land Mark" OnClick="SortMe" CommandArgument="landmarkname"
                                    CommandName="landmarkname"></asp:LinkButton>
                                <asp:ImageButton ID="landmarkname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="landmarkname" CausesValidation="False" CommandName="landmarkname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.landmarkname")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="City" OnClick="SortMe" CommandArgument="cityname"
                                    CommandName="cityname"></asp:LinkButton>
                                <asp:ImageButton ID="cityname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="cityname" CausesValidation="False" CommandName="cityname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.cityname")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="KM" OnClick="SortMe" CommandArgument="distencekm"
                                    CommandName="distencekm"></asp:LinkButton>
                                <asp:ImageButton ID="distencekm" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="distencekm" CausesValidation="False" CommandName="distencekm"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.distencekm")%>'
                                    ID="Label1" CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service type" OnClick="SortMe" CommandArgument="servicetype"
                                    CommandName="servicetype"></asp:LinkButton>
                                <asp:ImageButton ID="servicetype" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="servicetype" CausesValidation="False" CommandName="servicetype"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%# DataBinder.Eval(container,"DataItem.servicetype")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service Sub Group" OnClick="SortMe" CommandArgument="servicesubgroup"
                                    CommandName="servicesubgroup"></asp:LinkButton>
                                <asp:ImageButton ID="servicesubgroup" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="servicesubgroup" CausesValidation="False" CommandName="servicesubgroup"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%# DataBinder.Eval(container,"DataItem.servicesubgroup")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service Group" OnClick="SortMe" CommandArgument="servicegroup"
                                    CommandName="servicegroup"></asp:LinkButton>
                                <asp:ImageButton ID="servicegroup" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="servicegroup" CausesValidation="False" CommandName="servicegroup"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%# DataBinder.Eval(container,"DataItem.servicegroup")%>'
                                    CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="1" cellpadding="1" width="100%">
                    <tr>
                        <td width="35%">
                            &nbsp;</td>
                        <td valign="top" align="right" width="10%">
                            <asp:Button ID="btnsubmit" Text="Submit" runat="server" AccessKey="S"></asp:Button>
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="Button1" onclick="cancelme('../dr/drlist.aspx')" type="button" value="Cancel"
                                name="lbsubmit" runat="server" accesskey="C"></td>
                        <td width="45%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+T ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Cancel : <b>ALT+C</b></span>&nbsp;<span class="normalTextsmaller">Search
                        : <b>ALT+S</b></span></td>
        </tr>
    </table>
</asp:Content>
