<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.mraddatm" CodeFile="mraddatm.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<asp:Content runat=server ContentPlaceHolderID=CPH1 ID="c1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Master 
										Run&nbsp;<IMG alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;AddATM
										</font></font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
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
                                ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label> </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold">Master Run No </span>
                        </td>
                        <td valign="top" align="center" width="25%">
                            <span class="normalTextSmallerBold"></span>
                            <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" width="25%">
                           <span class="normalTextSmallerBold">Run Type </span></td>
                        <td valign="top" align="center" width="25%">
                            <asp:Label ID="lblruntype" runat="server" CssClass="normalTextSmallerBold"></asp:Label></td>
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
                                Enabled="False" Text="SG"></asp:CheckBox><asp:CheckBox ID="CBMANUAL1" runat="server"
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
                                Enabled="False" Text="SG"></asp:CheckBox><asp:CheckBox ID="CBMANUAL2" runat="server"
                                    CssClass="normalTextSmallerBold" Enabled="False" Text="Fixed"></asp:CheckBox></td>
                    </tr>
                       <tr>
                        <td valign="top" align="center" width="25%">
                            
                        </td>
                        <td valign="top" align="center" width="25%">                            
                            <asp:Label ID="lblservicetype1" runat="server" CssClass="normalTextSmallerBold" Visible="false"></asp:Label> </td>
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
              <div style="padding: 3px">
                       <span class="normalTextSmallerBold">ATM :</span>  <asp:TextBox ID="TextBoxATMNumber"  CssClass="normalTextSmallerBold" runat="server"></asp:TextBox>
                       
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       <span class="normalTextSmallerBold"> Billing Customer : </span> 
                        <asp:DropDownList ID="ddlBillingCustomer" runat="server" 
                           DataTextField="billtocustomer"  DataValueField="billtocustomerid" 
                           AutoPostBack="True" Width="300px">
                        </asp:DropDownList> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                       <span class="normalTextSmallerBold"> Customer : </span> 
                        <asp:DropDownList ID="ddlCustomer" runat="server" DataTextField="customername"  DataValueField="customerid">
                        </asp:DropDownList> 
                    &nbsp;&nbsp;
                            <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" AlternateText="Search"
                                ImageUrl="../../images/search1.gif"></asp:ImageButton>

                    </div>
                <div id="dvatm">
                  
                    <asp:DataGrid ID="dgatm" runat="server" AllowPaging="False" BorderColor="#ffffff"
                        BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" 
                        CellSpacing="0" CellPadding="2" BorderStyle="None"
                        AutoGenerateColumns="False" ShowFooter="true" DataKeyField="atmid" EnableViewState="True"
                        HeaderStyle-BackColor="#eeeeee" Width="100%" GridLines="None">
                        <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="20px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="20px"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                        runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbatm" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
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
                            <asp:TemplateColumn Visible="false">
                                <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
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
                            <asp:TemplateColumn Visible="false">
                                <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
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
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="300px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="300px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Bill To Customer' CommandArgument="ibbilltocustomer"
                                        CommandName="billtocustomer" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbbilltocustomer" CausesValidation="False" CommandName="billtocustomer"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Labelbilltocustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                             <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="300px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="300px" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbcustomername" runat="server" Text='Customer' CommandArgument="ibcustomername"
                                        CommandName="customername" OnClick="sortme"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcustomername" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbcustomername" CausesValidation="False" CommandName="customername"
                                        OnClick="sortme"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Labelcustomername" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                        Visible="True" />
                                </ItemTemplate>
                            </asp:TemplateColumn>

                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="Center" Width="300px" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="300px" VerticalAlign="Top" CssClass="grid-first-item">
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
                            <asp:TemplateColumn Visible="False">
                                <HeaderStyle HorizontalAlign="Center" Width="40px" CssClass="grid-header" VerticalAlign="Middle">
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
                                <HeaderStyle HorizontalAlign="Center" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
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
                                <HeaderStyle HorizontalAlign="Center" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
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
            <td class="normalTextSmaller" align="left" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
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
                            <input id="Button1" onclick="cancelme('mr.aspx')" type="button" value="Cancel" name="lbsubmit"
                                runat="server" accesskey="C"></td>
                        <td width="45%">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Cancel : <b>ALT+C</b></span></td>
        </tr>
    </table>
</asp:Content>
