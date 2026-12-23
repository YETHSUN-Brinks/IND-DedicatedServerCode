<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="DisableEmployees.aspx.vb" Inherits="DisableEmplyoees" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
   
    <script type="text/javascript">
   <!--
    function Showalert() {
        String;
    }
   //-->
</script>
<style type="text/css">
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
        
        #div_Popup
        {
            display: none;
            position: fixed;
            top: 10%;
            left: 45%;
            height: 200px;
            width: 500px;
            background-color: White;
            border: 2px solid black;
        }
    </style>
    <style type="text/css">
    .normalTextSmaller
{
    FONT-WEIGHT: normal;
    FONT-SIZE: 9pt;
    COLOR: #000000;
    FONT-FAMILY: Verdana,Tahoma,Arial, 'Times New Roman';
    TEXT-DECORATION: none;
}

        </style>
<td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                                       
                                                
                            <td valign="top" class ="smlheading"> 
                               <asp:Label ID="Label1" runat="server" Text="Branch"  
                     Width="75px" CssClass="smlHeading"></asp:Label>
                            <asp:DropDownList ID="ddlbranch" Width="350px" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid" validationgroup ="VV" AppendDataBoundItems="True">
                            </asp:DropDownList>
                            &nbsp;&nbsp;&nbsp;
                             <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="~/Images/search1.gif"
                                AlternateText="Search" ValidationGroup ="SV"  AccessKey="s"></asp:ImageButton>
                         <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                            
                        &nbsp;&nbsp;
                           
                                <asp:Button ID="btnExport" runat="server" Text="Export To Excel" />
                    

                        <td>
                       
                        </td> 
                    </tr>
                    </table>
                      <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
             <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Employee Details</asp:Label></td>
             </tr>
            </table>
                  <table cellspacing="2" cellpadding="0" border="0" width="100%">
                  <tr>
                  <td valign="top" class ="smlheading">
                     <asp:Label ID="Label2" runat="server" Text="Remarks"  
                     Width="75px" CssClass="smlHeading"></asp:Label>
                  <asp:TextBox ID="txtRemarks" runat="server" Width="350px"></asp:TextBox>
                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                  <asp:Label ID="Label13" runat="server" Text="Reason"  
                     Width="75px" CssClass="smlHeading"></asp:Label>
                            <asp:DropDownList ID="ddlReason" Width="250px" runat="server" 
                          CssClass="fr2" > 
                        
                            </asp:DropDownList>
                            &nbsp;&nbsp;&nbsp;
                            <input id="btnApply" accesskey="s" type="submit" validationgroup ="VV" 
                          value="Apply To All" name="lbsubmit0" runat="server"></td>
                  </tr>
                </table>
            </td>  

            
             <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
            
             <tr>
              <td height="1" colspan="2" valign="top" bgcolor="#ffffff" align="right">
                  <asp:Label ID="Label14" runat="server" Text="Count: "  
                     Width="75px" CssClass="smlHeading"></asp:Label>
                  <asp:Label ID="lblCount" runat="server"  Visible="True" /> 
                                   
                                    <br />
            </td>

            </tr>
                 <tr>
            <td align="left" height="600" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <%--  </div>--%>
                <asp:GridView ID="grdEmp" runat="server" DataKeyNames="userid"
                    runat="server" Width="100%" Height="500px"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                   BorderColor="#ffffff"  EmptyDataText="No Records Found" AllowPaging="false" AllowSorting="true" >
                   
                   
                    <HeaderStyle Font-Bold="True" Width="80px" Height="30px" CssClass="grid-header"></HeaderStyle>
                  <%--  <PagerStyle CssClass="smlheading"></PagerStyle>--%>
                    <RowStyle CssClass="normalTextSmaller" Height="30px" />
                    <AlternatingRowStyle CssClass="grid-alternate-item normalTextSmaller" Height="30px"></AlternatingRowStyle>
                <Columns>
           
                <asp:TemplateField HeaderStyle-Width="20px">
                <HeaderTemplate>
                <asp:checkbox id="chkSelectAll" runat="server" onclick = "checkAll(this);" />
                </HeaderTemplate>
                <ItemTemplate>
                <asp:checkbox id="chkSelect" runat="server" />
                </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="branchname" HeaderText="Branch"  SortExpression="branchname"/>
                <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="" SortExpression="EmpName"/>
                <asp:BoundField DataField="employeecode" HeaderText="Employee Code" ItemStyle-Width="80px" SortExpression="employeecode"/>
                <asp:BoundField DataField="username" HeaderText="Username" ItemStyle-Width="" SortExpression="Username"/>
                 <asp:BoundField DataField="EmployeeRollType" HeaderText="Roll" ItemStyle-Width="50px" SortExpression="EmployeeRollType"/>
                <asp:BoundField DataField="lastlogin" HeaderText="Last Login" ItemStyle-Width="130px" DataFormatString="{0:dd/MM/yyyy HH:mm}" SortExpression="lastlogin"/>
                <asp:BoundField DataField="NoOfDays" HeaderText="No. Of Days" ItemStyle-Width="" SortExpression="NoOfDays"/>
                <asp:TemplateField HeaderStyle-Width="200px" HeaderText="Remarks" SortExpression="Remarks">
                <ItemTemplate>
               <asp:TextBox runat ="server" ID="txtRemarks"></asp:TextBox>
                </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-Width="200px" HeaderText="Reason" SortExpression="Reason">
                <ItemTemplate>
              <asp:DropDownList runat="server" ID="ddlReason" DataTextField="rejectedreason" DataValueField="rejectedreasonid" ></asp:DropDownList>
                </ItemTemplate>
                </asp:TemplateField>
                </Columns>
              
                </asp:GridView>
              <%--  </div>--%>
                      </td>
                 </tr>
                 
             </table>             
              <table>
               <tr>
                       <td class="normalTextSmaller" align="left" colspan="2">
                          <asp:Label ID="lblShwMsg" runat="server" EnableViewState="False" 
                               Font-Size="Medium" ForeColor="Red"></asp:Label></td>
                       </tr>
                       <tr>
                       <td class="normalTextSmaller" align="center" colspan="2">
                          <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
                       </tr>
                </table>
             <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" validationgroup ="VV" value="Submit" name="lbsubmit" runat="server" onclick="return lbsubmit_onclick()">
                        </td>                       
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('branchemployees.aspx')"
                                value="Cancel" runat="server">
                        </td>
                        <td width="40%">
                      
                        </td>
                    </tr>
                </table>
             
  
 <script type = "text/javascript">
     function checkAll(objRef) {
         var GridView = objRef.parentNode.parentNode.parentNode;
         var inputList = GridView.getElementsByTagName("input");
         for (var i = 0; i < inputList.length; i++) {
             //Get the Cell To find out ColumnIndex
             var row = inputList[i].parentNode.parentNode;
             if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                 if (objRef.checked) {
                     //If the header checkbox is checked
                     //check all checkboxes
                     //and highlight all rows
                     //row.style.backgroundColor = "aqua";
                     inputList[i].checked = true;
                 }
                 else {
                     //If the header checkbox is checked
                     //uncheck all checkboxes
                     //and change rowcolor back to original
                     if (row.rowIndex % 2 == 0) {
                         //Alternating Row Color
                         //row.style.backgroundColor = "#C2D69B";
                     }
                     else {
                         //row.style.backgroundColor = "white";
                     }
                     inputList[i].checked = false;
                 }
             }
         }
     }
     function lbsubmit_onclick() {

     }

     function lbsubmit_onclick() {

     }


 </script> 
  
</asp:Content>

