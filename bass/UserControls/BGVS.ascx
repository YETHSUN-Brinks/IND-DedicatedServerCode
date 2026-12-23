<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.BGVS" CodeFile="BGVS.ascx.vb" %>



<table cellspacing="2" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
           <asp:Label ID="lbltitle" Text="Enter BGVS Details" runat="server"></asp:Label>
             <asp:Label ID="lblDailyrunid" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteDp" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevDep" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblArrive" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblIsNotFirst" Style="display: none;" Text="FALSE" runat="server"></asp:Label>
            <asp:Label ID="lblDefKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteKm" Style="display: none;" runat="server"></asp:Label>
        </td>
    </tr>
    
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Atm Off 1</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
            
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Km </span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Arrival Date </span>
        </td>
        
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:Label ID="format" runat ="server" Text ="dd/mm/yyyy" ForeColor ="Red" Font-Size ="Small"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Arrival Time</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="Txtarriavaltime" runat="server" MaxLength="5" CssClass="fr2"></asp:TextBox>
            <asp:Label ID="Label2" runat ="server" Text ="HH:MM" ForeColor ="Red" Font-Size ="Small"></asp:Label>
        </td>
    </tr>
   
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Departure Date </span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
             <asp:Label ID="Label1" runat ="server" Text ="dd/mm/yyyy" ForeColor ="Red" Font-Size ="Small"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Departure Time </span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtdepturetime" runat="server"  MaxLength="5" CssClass="fr2"></asp:TextBox>
             <asp:Label ID="Label3" runat ="server" Text ="HH:MM" ForeColor ="Red" Font-Size ="Small"></asp:Label>
        </td>
    </tr>
   
  
    
    <tr>
        <td valign="top" align="left" width="30%">
            <asp:Label ID="lbloprresult" Visible="true" CssClass="normalTextSmallerBold" Text="Operation Result"
                runat="server"></asp:Label>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:DropDownList ID="ddloprresult" CssClass="fr2" Visible="true" runat="server">
                <asp:ListItem Value="0">--Select</asp:ListItem>
                <asp:ListItem Value="17">Completed Case</asp:ListItem>
                <asp:ListItem Value="15">Not Completed Case</asp:ListItem>
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="middle" align="left" width="30%">
        </td>
        <td valign="middle" align="left" width="70%">
            <asp:Button ID="btnsubmit" runat="server" Text="Submit"></asp:Button>&nbsp;
            <input onclick="cancelme('rslist.aspx')" type="button" value="Cancel"/>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normaltextsmaller" runat="server"></asp:Label>
        </td>
    </tr>
     <asp:Label ID="lblstarttime" runat ="server" Visible="false" ForeColor ="Red" Font-Size ="Small"></asp:Label>
    <asp:Label ID="lblEndtime" runat ="server" Visible="false" ForeColor ="Red" Font-Size ="Small"></asp:Label>
</table>
