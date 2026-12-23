<%@ Page Language="vb" AutoEventWireup="false"   Inherits="BASS.CDPStatus"  CodeFile="CDPStatus.aspx.vb"  MasterPageFile="~/MPBASSMain.master" %>
<asp:Content  runat=server ContentPlaceHolderID="CPH1"> </asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH2">
    <Table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td >     &nbsp;</td>
        </tr>
        <tr>
            <th >
               CDP STOP STATUS
                <asp:Label ID="lblip" runat=server></asp:Label>
                
            </th>
        </tr>        
        
        <tr>
            <td align="center" valign="top" width="100%" class="grid-header" bgcolor="#117fc0">
            <asp:Label ID="lbltitle" ForeColor="white" Text="Stop Status" runat="server"></asp:Label></td>
            
        </tr>
        <tr>
                              
           <td align="center" width="100%" valign=top>
           	<asp:DataGrid ID="dgInComplete"  runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                                        BorderColor="#ffffff" >
                                                        <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>                                                       
                                                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                                        <Columns>
                                                            
                                                            <asp:TemplateColumn HeaderText="Branch Name">
                                                                <HeaderStyle HorizontalAlign="left"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                  <asp:LinkButton ID="lbranch"  CausesValidation =false  runat="server" Text='Branch' CommandArgument="ibbranch"
                                                                        CommandName="branchname" OnClick="Sort"></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibbranch"  CausesValidation =false runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibbranch" CommandName="branchname"  ></asp:ImageButton>                                                                        
                                                                        
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                                                        runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            <asp:TemplateColumn HeaderText="Nos Of Completed Stop">
                                                                <HeaderStyle HorizontalAlign="Center"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                   <asp:LinkButton ID="lbqty"  CausesValidation =false OnClick="Sort" runat="server" Text='Completed Stop' CommandArgument="ibqty"
                                                                        CommandName="comp" ></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibqty"  CausesValidation =false runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibqty" CommandName="qty"></asp:ImageButton>                                                                        
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                <asp:Label ID="lblcdpid"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "comp")%>'  runat="server" />                                                                                                                                                                                                        
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                             <asp:TemplateColumn HeaderText="Nos Of In Completed Stop">
                                                                <HeaderStyle HorizontalAlign="Center"  CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="Center"  VerticalAlign="Top" CssClass="grid-first-item">
                                                                </ItemStyle>
                                                                <HeaderTemplate>
                                                                   <asp:LinkButton ID="lbincomp"  CausesValidation =false OnClick="Sort" runat="server" Text='Pending Stop' CommandArgument="ibincomp"
                                                                        CommandName="incomp" ></asp:LinkButton>
                                                                    <asp:ImageButton ID="ibincomp"  CausesValidation =false runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                        Visible="false" CommandArgument="ibincomp" CommandName="qty"></asp:ImageButton>                                                                        
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                <asp:Label ID="lblcdpid"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "incomp")%>'  runat="server" />                                                                                                                                                                                                        
                                                                </ItemTemplate>
                                                            </asp:TemplateColumn>
                                                            
                                                        </Columns>
                                                    </asp:DataGrid>
           </td>
            
            
        </tr>
    </Table>
</asp:Content>
