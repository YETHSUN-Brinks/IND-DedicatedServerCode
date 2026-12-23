<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmReportConfigration.aspx.vb" Inherits="frmReportConfigration"  MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
 <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Route Sheet<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Report Configration</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language =javascript >
    </script>
    <div>
    <table class="tan-border" cellpadding ="1" cellspacing ="1" width="100%" border="0">
    <tr>
    <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                        <asp:Label ID="lbltitle" runat="server">Create Report Configration</asp:Label>
                    </td>
    </tr>
    <tr >
    <td valign="top" align="right" width="100px">
    <span class="normalTextSmallerBold"><b><label>Report :</label></b></span>
    </td>
    <td align="left" >
        <asp:DropDownList ID="ddlReport" AutoPostBack="true"  runat="server" Width="400px">
        </asp:DropDownList>
    </td>
    </tr>
    <br />
    <tr>
    <td valign="top" align="right"   width="100px">
    <span class="normalTextSmallerBold"><b><label>Selection Fields:</label></b></span>
    </td>
    <td valign="top" align="left" bgcolor="#eeeeee">
        <div id ="DivSelection" style="width:500;height:210;overflow:auto" >
        <asp:GridView ID="gvReportSelection" runat="server" Width="450px" 
            AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" 
            BorderStyle="None" BorderWidth="1px">
            <RowStyle ForeColor="#000066" Font-Size="X-Small" />
            <Columns>
            <asp:TemplateField FooterStyle-Font-Size="X-Small"  >
            <ItemTemplate>
            <asp:CheckBox ID="chkSelection" runat="server" Width="30px"  />
            </ItemTemplate> 
            </asp:TemplateField>
                <asp:BoundField DataField="name" HeaderText="Column" >
                <HeaderStyle HorizontalAlign="Left"  Width="250px" ForeColor="White" Font-Size="X-Small" />
                </asp:BoundField>
              <asp:TemplateField HeaderText="Alias">
 <HeaderStyle HorizontalAlign="Left"  Width="150px"  ForeColor="White" Font-Size="X-Small"  />
            <ItemTemplate>
            <asp:TextBox  ID="txtAlias" runat="server" Width="150px"  />
            </ItemTemplate> 
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order">
 <HeaderStyle HorizontalAlign="Left"  Width="70px"  ForeColor="White" Font-Size="X-Small" />
            <ItemTemplate>
            <asp:TextBox  ID="txtOrder" runat="server" Width="70px"  />
            </ItemTemplate> 
            </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
        </asp:GridView>
        </div>
    </td>
    </tr>
    <br />
    <tr>
    <td valign="top" align="right"   width="100px">
    <span class="normalTextSmallerBold"><b><label>Search Fields:</label></b></span> 
    </td>
    <td align="left"  >
        <div id ="DivSearch" style="width:1250;height:235;overflow:auto">
        <asp:GridView ID="gvReportSearchCriteria" runat="server" Width="700px" 
            AutoGenerateColumns="False" BackColor="White" BorderColor="#CCCCCC" 
            BorderStyle="None" BorderWidth="1px">
            <RowStyle ForeColor="#000066" Font-Size="X-Small"  />
            <Columns>
            <asp:TemplateField>
            <ItemTemplate>
            <asp:CheckBox ID="chkSearch" runat="server" Width="30px"  />
            </ItemTemplate> 
            </asp:TemplateField>
                <asp:BoundField DataField="name" HeaderText="Column" >
                <HeaderStyle HorizontalAlign="Left"  Width="200px"  ForeColor="White" Font-Size="X-Small" />
                </asp:BoundField>
               <asp:TemplateField HeaderText="Controle">
               <HeaderStyle HorizontalAlign="Left"  Width="120px"  ForeColor="White" Font-Size="X-Small" />
<ItemTemplate>
    <asp:DropDownList ID="ddlControlType" runat="server" AutoPostBack="true"  Width="120px" OnSelectedIndexChanged ="ddlControlType_SelectionChanged">
        <asp:ListItem Value="1">Textbox</asp:ListItem>
        <asp:ListItem Value="2">DropdownList</asp:ListItem>
        <asp:ListItem Value="3">DateTimePicker</asp:ListItem>
        <asp:ListItem Value="4">CheckBoxList</asp:ListItem>
    </asp:DropDownList>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Depended">
               <HeaderStyle HorizontalAlign="Left"  Width="150px"  ForeColor="White" Font-Size="X-Small" />
<ItemTemplate>
    <asp:DropDownList ID="ddlDependedColumn" runat="server" Width="150px">
    </asp:DropDownList>
</ItemTemplate>
</asp:TemplateField>

 <asp:TemplateField HeaderText="Caption">
 <HeaderStyle HorizontalAlign="Left"  Width="130px"  ForeColor="White" Font-Size="X-Small" />
            <ItemTemplate>
            <asp:TextBox  ID="txtCaption" runat="server" Width="130px"  />
            </ItemTemplate> 
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Source">
               <HeaderStyle HorizontalAlign="Left"  Width="160px"  ForeColor="White" Font-Size="X-Small" />
<ItemTemplate>
    <asp:DropDownList ID="ddlSource" runat="server" AutoPostBack="true"  Width="160px" OnSelectedIndexChanged ="ddlSourceColumn_SelectionChanged">
    </asp:DropDownList>
</ItemTemplate>
</asp:TemplateField>
            <asp:TemplateField HeaderText="Display Member">
               <HeaderStyle HorizontalAlign="Left"  Width="160px"  ForeColor="White" Font-Size="X-Small" />
<ItemTemplate>
    <asp:DropDownList ID="ddlDisplayMem" runat="server" Width="160px">
        </asp:DropDownList>
</ItemTemplate>
</asp:TemplateField>
            <asp:TemplateField HeaderText="Value Member">
               <HeaderStyle HorizontalAlign="Left"  Width="160px"  ForeColor="White" Font-Size="X-Small" />
<ItemTemplate>
    <asp:DropDownList ID="ddlValueMem" runat="server" Width="160px">
     </asp:DropDownList>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="SP Parameters">
               <HeaderStyle HorizontalAlign="Left"  Width="150px"  ForeColor="White" Font-Size="X-Small" />
<ItemTemplate>
    <asp:DropDownList ID="ddlSPParameter" runat="server" Width="150px">
     </asp:DropDownList>
</ItemTemplate>
</asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White"  Font-Size="X-Small" />
        </asp:GridView>
        </div> 
        </td>
    </tr>
    <br />
    </table>
    <table class="tan-border" cellpadding ="1" cellspacing ="1" width="100%" border="0">
    <tr >
    <td  width="100px">
    </td >
    <td >
    <asp:Button ID="btnset" runat="server" Text="Set" Width ="80px" />
    </td >
    </tr>
    <tr >
    <td  width="100px">
    </td >
    <td >
    <asp:Label ID="lblMessage" runat="server" Font-Size="X-Small" />
    </td >
    </tr>
    </table>
    </div>
</asp:Content>