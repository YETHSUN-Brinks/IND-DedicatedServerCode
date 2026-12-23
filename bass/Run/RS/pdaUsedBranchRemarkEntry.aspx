<%@ Page Language="VB" AutoEventWireup="false" CodeFile="pdaUsedBranchRemarkEntry.aspx.vb" Inherits="BASS.Run_RS_pdaUsedBranchRemarkEntry" MasterPageFile="~/MPBASSMain.master" %>


<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    <script language="javascript">
        function validation() {
            var objddlReason = document.getElementById('<%=ddlReason.ClientID%>');
            var objtxtRemark = document.getElementById('<%=txtRemark.ClientID%>');
            if (objddlReason.options[objddlReason.selectedIndex].value == "NA") {
                alert("Please select the Reason");
                return false;
            }
            if (objtxtRemark.innerText == "") {
                alert("Please Enter the Remarks");
                return false;
            }

            return true;
        }
        </script>

    <div style="width:100%;">
         <table cellspacing="0" cellpadding="1" align="left" border="0">
             <tr>
                <td align="left" height="100px" style="font-size:14px">
                    PDA used on this route does't belong to your branch office. Originally it is allocated to <span id="txtBrName" runat="server" style="color:red;"></span>. 
                    Please fill asset transfer form and submit to HO IT and Finance team.<br />
                    <br/>Please note IMEI number of used device is <span id="txtImeiNo" runat="server" style="color:red;"></span>
                </td>
            </tr>
             <tr align="center"><td height="30px" style="font-size:12px;font-weight:bold;text-decoration:underline">Below are the contact detail for dispatching Asset Transfer Form</td></tr>
             <tr>
                 <td>
                 <table cellpadding="1" cellspacing="1" border="1" align="center" style="font-size:14px;">
                     <tr>
                         <th>Department</th>
                         <th>Contact Person</th>
                         <th>Email ID</th>
                     </tr>
                     <tr>
                        <td>Account</td>
                         <td>Sagar Nikam</td>
                         <td>Sagar.Nikam@BrinksGlobal.com</td>
                     </tr>
                     <tr>
                        <td>IT</td>
                         <td>Support Team</td>
                         <td>IN_ITSupport@BrinksGlobal.com</td>
                     </tr>
                     <tr>
                        <td>IT</td>
                         <td>Rohan Soni</td>
                         <td>Rohan.Soni@BrinksGlobal.com</td>
                     </tr>
                 </table>
                     </td>
             </tr>
             <tr align="center">
                 <td height="50px" style="font-size:14px">You can download Asset Transfer form by click  on <asp:LinkButton runat="server" Font-Underline="true" ForeColor="blue" ToolTip="Click to Download" ID="lnkbtnDownload" Text="Download" /></td>
              </tr>
            <tr>
                <td align="center" height="67px">
                    <div style="width:125px;float:left;margin-left:216px;font-size:14px;">Reason:</div>
                <div style="width:340px;margin-left:-79px;"><asp:DropDownList ID="ddlReason" runat="server" CssClass="fr2" DataTextField="rejectedreason"
                                DataValueField="rejectedreasonid" Width="250" Height="25" style="float:left;">
                 </asp:DropDownList></div>
                    </td>
            </tr>
            <tr>
                <td align="center" height="67px"><div style="width:125px;float:left;margin-left:210px;font-size:14px;">Remarks:</div>
                <div style="width:350px;margin-left:-79px;">
                    <textarea id="txtRemark" runat="server" maxlength="500" rows="10"  cols="44" style="resize:none"></textarea>
                    </div>
                </td>
            </tr>
            <tr>
                <td align="center" height="67px">
                    <div style="margin-left:-294px;">
                    <input type="button" runat="server" id="btnSubmit" value="Submit" onmouseover="validation()" />
                    <input type="button" runat="server" id="btnCancel" value="Cancel" onclick="window.history.back()" />

                        </div>
                </td>
            </tr>
        </table>
        </div>
   </asp:Content>
