<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.mrupdateatm" CodeFile="mrupdateatm.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>

<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="d1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master
                Run&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
                    size="1">&nbsp; UpdateATM </font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <table class="tan-border" width="100%" border="0">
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
                        <td valign="top" align="center" width="25%" style="height: 17px">
                            <span class="normalTextSmallerBold">Master Run No </span>
                        </td>
                        <td valign="top" align="center" width="25%" style="height: 17px">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                    ID="lblshiftid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                        ID="lblst" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                            ID="lblet" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                            <asp:Label
                                            ID="lblDayno" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                            <asp:Label
                                            ID="lblruntypenew" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                            </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Atm Officer 1 </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:CheckBox
                                ID="CBMH1" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="MH">
                            </asp:CheckBox><asp:CheckBox ID="CBSNG1" runat="server" CssClass="normalTextSmallerBold"
                                Enabled="False" Text="S&amp;G"></asp:CheckBox><asp:CheckBox ID="CBMANUAL1" runat="server"
                                    CssClass="normalTextSmallerBold" Enabled="False" Text="Fixed"></asp:CheckBox></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Atm Officer 2 </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmoff2" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:CheckBox
                                ID="CBMH2" runat="server" CssClass="normalTextSmallerBold" Enabled="False" Text="MH">
                            </asp:CheckBox><asp:CheckBox ID="CBSNG2" runat="server" CssClass="normalTextSmallerBold"
                                Enabled="False" Text="S&amp;G"></asp:CheckBox><asp:CheckBox ID="CBMANUAL2" runat="server"
                                    CssClass="normalTextSmallerBold" Enabled="False" Text="Fixed"></asp:CheckBox></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#000000">
                <img height="0" src="../../images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                <asp:DataGrid ID="dgatm" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                    AutoGenerateColumns="False" ShowFooter="true" DataKeyField="masterrunatmid" EnableViewState="True"
                    HeaderStyle-BackColor="#eeeeee" Width="100%">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                    CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbatmid" CausesValidation="False" CommandName="atmnumber"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Center" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lblocation" runat="server" Text='Location' CommandArgument="iblocation"
                                    CommandName="locationname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="iblocation" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lblocation" CausesValidation="False" CommandName="locationname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locationname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="Center" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbcash" runat="server" Text='Landmark' CommandArgument="ibcash"
                                    CommandName="landmarkname" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibcash" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbcash" CausesValidation="False" CommandName="landmarkname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>                             
                                <asp:Label ID="lblcash" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.landmarkname")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatus" runat="server" Text='KM' CommandArgument="ibstatus"
                                    CommandName="distkmfrombranch" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatus" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbstatus" CausesValidation="False" CommandName="distkmfrombranch"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstatus" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.distkmfrombranch")%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="120px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbservice" runat="server" Text='Service' CommandArgument="ibservice"
                                    CommandName="servicetypeid" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibservice" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbservice" CausesValidation="False" CommandName="servicetypeid"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblserviceid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetypeid")%>'
                                    Visible="False" />
                                <asp:Label ID="lblgrpid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicegroupid")%>'
                                    Visible="False" />
                                <asp:DropDownList ID="ddlservice" DataValueField="servicetypeid" DataTextField="servicetype"
                                    runat="server" CssClass="fr2">
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbat" runat="server" Text='Arrival Time' CommandArgument="ibat"
                                    CommandName="arrivaltime" OnClick="sortme"></asp:LinkButton>
                                <asp:ImageButton ID="ibat" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="lbat" CausesValidation="False" CommandName="arrivaltime"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="txtat" CssClass="fr4" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.arrivaltime")%>'>
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemTemplate>
                                <asp:Button ID="btnUpdate" CssClass="normaltextsmaller" Text='Update' runat="server"
                                    CommandName="Update"></asp:Button>
                                    <asp:Label ID="lblstoptypeid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stoptypeid")%>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid></td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="left" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
                <asp:HiddenField ID="Hdnrouteno" runat="server" />
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table width="100%" border="0">
                    <tbody>
                        <tr>
                            <td valign="top" align="right" width="25%">
                            </td>
                            <td valign="top" align="left" width="75%">
                                <input onclick="cancelme('mr.aspx')" type="button" value="Cancel" accesskey="C">
                                <asp:Button ID="btnsubmit" Text="Add More Atm" runat="server" AccessKey="A" Visible='<%# Session("IsAddAtmAllowed")%>'>
                                </asp:Button>
                                <asp:Button runat="server" ID="btnsubmitstops" Text="Add More Stops" AccessKey="S"
                                    Visible='<%# Session("IsAddStopAllowed")%>'></asp:Button>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Cancel: <b>ALT+C ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Add ATM : <b>ALT+A</b></span>&nbsp;<span class="normalTextsmaller">Add
                        Stop : <b>ALT+S</b></span></td>
        </tr>
    </table>
</asp:Content>
