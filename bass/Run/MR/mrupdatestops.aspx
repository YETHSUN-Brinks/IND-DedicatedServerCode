<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.mrupdatestops" CodeFile="mrupdatestops.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master
                Run&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
                    size="1">&nbsp; UpdateStops </font></font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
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
                                ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                            <asp:HiddenField runat="server" ID="hdnisdcvroute" />

                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Master Run No </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                    ID="lblshiftid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                        ID="lblst" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><asp:Label
                                            ID="lblet" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                            <asp:Label
                                            ID="lblDayno" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                            
                                            </td>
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
                <asp:DataGrid ID="dgupdatestops" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None"
                    AutoGenerateColumns="False" ShowFooter="true" EnableViewState="True" DataKeyField="stopid"
                    HeaderStyle-BackColor="#eeeeee" Width="100%">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="230px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="230px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Stop Name" OnClick="SortMe" CommandArgument="stopdesc"
                                    CommandName="stopdesc" ID="Linkbutton1"></asp:LinkButton>
                                <asp:ImageButton ID="stopdesc" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopdesc" CausesValidation="False" CommandName="stopdesc"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.stopdesc")%>'
                                    CssClass="normaltextsmaller" ID="Label1">
                                </asp:Label>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.srvicetypeid")%>'
                                    Visible="False" ID="lblsrvicetypeid">
                                </asp:Label>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.masterruncitid")%>'
                                    Visible="False" ID="lblmasterruncitid">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn Visible=false>
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Land Mark" OnClick="SortMe" CommandArgument="landmarkname"
                                    CommandName="landmarkname" ID="Linkbutton3"></asp:LinkButton>
                                <asp:ImageButton ID="landmarkname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="landmarkname" CausesValidation="False" CommandName="landmarkname"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.landmarkname")%>'
                                    CssClass="normaltextsmaller" ID="Label3">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="False">
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="KM" OnClick="SortMe" CommandArgument="distencekm"
                                    CommandName="distencekm" ID="Linkbutton5"></asp:LinkButton>
                                <asp:ImageButton ID="distencekm" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="distencekm" CausesValidation="False" CommandName="distencekm"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%#DataBinder.Eval(container,"DataItem.distencekm")%>'
                                    ID="Label5" CssClass="normaltextsmaller">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="130px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="130px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service type" OnClick="SortMe" CommandArgument="servicetype"
                                    CommandName="servicetype" ID="Linkbutton6"></asp:LinkButton>
                                <asp:ImageButton ID="servicetype" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="servicetype" CausesValidation="False" CommandName="servicetype"
                                    OnClick="sortme"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" Text='<%# DataBinder.Eval(container,"DataItem.srvicetypeid")%>'
                                    CssClass="normaltextsmaller" Visible="False">
                                </asp:Label>
                                <asp:Label runat="server" Text='<%# DataBinder.Eval(container,"DataItem.servicegroupid")%>'
                                    CssClass="normaltextsmaller" Visible="False" ID="lblgrpid">
                                </asp:Label>
                                <asp:DropDownList runat="server" ID="ddlservicetype" DataTextField="servicetype"
                                    DataValueField="servicetypeid">
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Arrival Time" ID="Linkbutton7"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox runat="server" ID="txtat" CssClass="fr5" Text='<%#DataBinder.Eval(container,"DataItem.arrivaltime")%>'>
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Update" ID="Linkbutton8"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Button runat="server" Text="Update" ID="btnupdate" CommandName="Update"></asp:Button>
                                <asp:Label ID="lblstoptypeid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.stopid")%>'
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
                    <tr>
                        <td valign="top" align="right" width="20%">
                        </td>
                        <td valign="top" align="left" width="55%">
                            <input onclick="cancelme('mr.aspx')" type="button" value="Cancel" accesskey="C">
                            <asp:Button ID="btnsubmitatm" Text="Add More Atm" runat="server"  Visible='<%# Session("IsAddAtmAllowed")%>' AccessKey="A"></asp:Button>
                            <asp:Button runat="server" ID="btnsumbitstops" Text="Add More Stops" Visible='<%# Session("IsAddStopAllowed")%>' AccessKey="S"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Cancel: <b>ALT+C ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Add ATM : <b>ALT+A</b></span>&nbsp;<span class="normalTextsmaller">Add
                        STop : <b>ALT+S</b></span></td>
        </tr>
    </table>
</asp:Content>
