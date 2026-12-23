<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.traddatm" CodeFile="traddatm.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<asp:Content ContentPlaceHolderID=CPH1 runat=server ID="c1">
    &nbsp;&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Daily Run&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Add Atm</font></font>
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
                            <span class="normalTextSmallerBold">BRANCH/Temp Run </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:Label ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label><span
                                class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:Label ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Atm Officer 1 </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:CheckBox
                                ID="CBMH1" runat="server" CssClass="normalTextSmallerBold" Text="MH" Enabled="False">
                            </asp:CheckBox><asp:CheckBox ID="CBSNG1" runat="server" CssClass="normalTextSmallerBold"
                                Text="SG" Enabled="False"></asp:CheckBox>
                            <asp:CheckBox ID="CBMANUAL1" runat="server" CssClass="normalTextSmallerBold" Text="Fixed" Enabled="False"></asp:CheckBox>
                            <asp:CheckBox ID="cbperto1" runat="server" CssClass="normalTextSmallerBold" Text="Perto" Enabled="False"></asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Atm Officer 2 </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblatmoff2" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:CheckBox
                                ID="CBMH2" runat="server" CssClass="normalTextSmallerBold" Text="MH" Enabled="False">
                            </asp:CheckBox><asp:CheckBox ID="CBSNG2" runat="server" CssClass="normalTextSmallerBold"
                                Text="SG" Enabled="False"></asp:CheckBox><asp:CheckBox ID="CBMANUAL2" runat="server"
                                    CssClass="normalTextSmallerBold" Text="Fixed" Enabled="False"></asp:CheckBox>
                            <asp:CheckBox ID="cbperto2" runat="server"
                                    CssClass="normalTextSmallerBold" Text="Perto" Enabled="False"></asp:CheckBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#0066cc" colspan="2" height="1">
                <img height="1" src="../../images/0x0.gif" border="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" width="100%" border="0">
                    <tr>
                        <td class="smlheading" valign="top" width="15%">
                            Customer</td>
                        <td class="smlheading" valign="top" width="15%">
                            Atm Id</td>
                        <td class="smlheading" valign="top" width="15%">
                            Route No</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;</td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr4" DataValueField="customerid"
                                DataTextField="customername">
                            </asp:DropDownList></td>
                        <td valign="top">
                            <asp:TextBox ID="txtatmid" runat="server" CssClass="fr4"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtroute" runat="server" CssClass="fr4"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtlocation" runat="server" CssClass="fr4" Visible="False"></asp:TextBox></td>
                        <td valign="top">
                            <asp:TextBox ID="txtlandmark" runat="server" CssClass="fr4" Visible="False"></asp:TextBox></td>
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
        <tr>
            <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                <div id="dvatm">
                    <asp:DataGrid ID="dgatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" DataKeyField="atmid" ShowFooter="true" AutoGenerateColumns="False"
                        BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                        BorderColor="#ffffff" AllowPaging="False">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="14px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="35px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="CheckAll"  OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                        runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbatm" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn Visible="true">    
                                <HeaderStyle HorizontalAlign="left" Width="121px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="121px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcust" runat="server" Text='Customer' CommandArgument="ibcust"
                                        CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcust" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbcust" CausesValidation="False" CommandName="customername"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label4" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                        CommandName="atmnumber" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibatmid" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbatmid" CausesValidation="False" CommandName="atmnumber"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="221px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="221px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbaddress" runat="server" Text='Address' CommandArgument="ibaddress"
                                        CommandName="atmaddress" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibaddress" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbaddress" CausesValidation="False" CommandName="atmaddress"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmaddress")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="30px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="30px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbroute" runat="server" Text='Route' CommandArgument="ibroute"
                                        CommandName="routeno" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibroute" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbroute" CausesValidation="False" CommandName="routeno"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label3" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.routeno")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn Visible="False">
                                <HeaderStyle HorizontalAlign="left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbloc" runat="server" Text='Location' CommandArgument="ibloc"
                                        CommandName="locationname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibloc" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbloc" CausesValidation="False" CommandName="locationname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locationname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn Visible="True">
                                <HeaderStyle HorizontalAlign="left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcash" runat="server" Text='Landmark' CommandArgument="ibcash"
                                        CommandName="landmarkname" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcash" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbcash" CausesValidation="False" CommandName="landmarkname"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcash" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.landmarkname")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn Visible="False">
                                <HeaderStyle HorizontalAlign="left" Width="40px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="40px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbstatus" runat="server" Text='KM' CommandArgument="ibstatus"
                                        CommandName="distkmfrombranch" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstatus" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbstatus" CausesValidation="False" CommandName="distkmfrombranch"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstatus" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.distkmfrombranch")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbupperlock" runat="server" Text='Upper' CommandArgument="ibupperlock"
                                        CommandName="upperlock" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibupperlock" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbupperlock" CausesValidation="False" CommandName="upperlock"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblupper" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.upperlock")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lblowerlock" runat="server" Text='Lower' CommandArgument="iblowerlock"
                                        CommandName="lowerlock" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="iblowerlock" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lblowerlock" CausesValidation="False" CommandName="lowerlock"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbllower" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.lowerlock")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            
                        </Columns>
                    </asp:DataGrid></div>
            </td>
        </tr>
        <tr>
            <td align="left" colspan="2">
                <img alt="" src="../../Images/combo.GIF">
                <span class="normalTextSmallerBold">Atm Id not Match with Atm Officer 1 Combo Access
                </span>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="1" cellpadding="1" width="100%">
                    <tr>
                        <td width="35%">
                            &nbsp;</td>
                        <td valign="top" align="right" width="10%">
                            <asp:Button ID="btnsubmit" runat="server" AccessKey="S" Text="Submit"></asp:Button></td>
                        <td valign="top" align="right" width="10%">
                            <input id="Button1" onclick="cancelme('../dr/drlist.aspx')" accesskey="C" type="button"
                                value="Cancel" name="lbsubmit" runat="server"></td>
                        <td width="45%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        </table>
</asp:Content>
