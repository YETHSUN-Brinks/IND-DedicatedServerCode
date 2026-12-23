<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ImeiEdit.aspx.vb" Inherits="BASS.Run_DR_ImeiEdit" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>IMEI EDIT</title>

    <style type="text/css">
        body, th, span {
            font-weight: bold;
        }

        body, tr {
            margin-left: 2px;
            margin-right: 2px;
        }

        .centered th {
            text-align: center;
            font-weight: bold;
        }

        .centered td {
            text-align: center;
            font-weight: normal;
        }

        .btnadd {
            padding: 5px 30px;
            margin: 20px 2px 0px 550px;
        }

        .btn {
            padding: 5px 30px;
            margin-left:10px;
        }

        .labels td span {
            margin-right: 10px;
        }
    </style>

   <script type="text/javascript">
       function closeWindow() {
           window.close();
           return false; 
       }
   </script>

</head>
<body>
    <form id="form1" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" border="0">
            <tr>
                <td valign="middle">
                    <asp:Panel ID="pnl" runat="server">
                        <table cellspacing="0" cellpadding="0" width="100%" border="0">
                            <tr>
                                <td style="text-align: center;">
                                    <h2 style="background-color: blue; color: black;">Add Entry</h2>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" width="100%">
                                    <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                        <tr class="labels">
                                            <td>
                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                    <tr>
                                                        <td valign="top" align="left" width="15%">
                                                            <span>Run Date :</span>
                                                            <asp:Label ID="lblrundate" runat="server" Style="color: red;"></asp:Label>

                                                        </td>
                                                        <td valign="top" align="left" width="20%">
                                                            <span>Branch Name :</span>
                                                            <asp:Label ID="lblbranchname" runat="server" Style="color: red;"></asp:Label>

                                                        </td>
                                                        <td valign="top" align="left" width="0%">
                                                            <asp:Label ID="lblbranchid" runat="server" Style="color: red;" Visible="false"></asp:Label>

                                                        </td>

                                                        <td valign="top" align="left" width="10%">
                                                            <span>Run No :</span>
                                                            <asp:Label ID="lblrno" runat="server" Style="color: red;"></asp:Label>

                                                        </td>

                                                        <td valign="top" align="left" width="55%">
                                                            <span>Custodian :</span>
                                                            <asp:Label ID="lblcustodian" runat="server" Style="color: red;"></asp:Label>

                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <h2></h2>
                                            </td>

                                        </tr>

                                        <tr class="labels">
                                            <td>
                                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                    <tr>
                                                        <td width="15%">
                                                            <span>Branch :<span style="color: #F00;">*</span></span>
                                                            <asp:Label ID="lblbranch" runat="server"></asp:Label>
                                                            <asp:DropDownList ID="ddlBranch" runat="server" AutoPostBack="True">
                                                                <asp:ListItem Text="-- Select --" Value=""></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td width="20%" align="left">
                                                            <span>Employee :<span style="color: #F00;">*</span></span>
                                                            <asp:Label ID="lblEmp" runat="server"></asp:Label>
                                                            <asp:DropDownList ID="ddlEmployee" runat="server">
                                                                <asp:ListItem Text="-- Select --" Value="" style="text-align: center;"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>



                                        </tr>

                                        <tr>
                                            <td>
                                                <h2></h2>
                                            </td>

                                        </tr>

                                      <tr>
                                           <td valign="top" align="left">
                                               <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                   <tr>
                                                       <td style="width: 50%; vertical-align: top;">
                                                           <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                               <tr>
                                                                   <td>
                                                                       <span style="margin-right: 29px;">Reason :<span style="color: #F00;">*</span></span>
                                                                       <asp:Label ID="lblReason" runat="server" CssClass="normalTextSmaller"></asp:Label>
                                                                       <asp:DropDownList ID="ddlreason" runat="server">
                                                                       </asp:DropDownList>
                                                                   </td>
                                                               </tr>

                                                                <tr>
                                                                   <td>
                                                                       <h2></h2>
                                                                   </td>
                                                              
                                                               </tr>

                                                               <tr>
                                                                   <td>
                                                                       <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                                           <tr>
                                                                               <td valign="top" style="width: 100px;">
                                                                                   <span>Remarks :<span style="color: #F00;">*</span></span>
                                                                               </td>
                                                                               <td>
                                                                                   <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Rows="4" Columns="50" MaxLength="250"></asp:TextBox>
                                                                               </td>
                                                                           </tr>
                                                                       </table>
                                                                   </td>
                                                               </tr>
                                                           </table>
                                                       </td>
                                       
                                                       <td style="width: 50%; vertical-align: top;">
                                                           <table width="100%" cellpadding="0" cellspacing="0" border="0">

                                                               <tr>
                                                                   <td>
                                                                       <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                                                            <tr>
                                                                                <td>
                                                                                    <h2></h2>
                                                                                </td>
                                                                            
                                                                            </tr>
                                                                           <tr>
                                                                               <td valign="top" style="width: 100px;">
                                                                                   <span id="lblremarks2" runat="server" >Remarks :<span style="color: #F00;">*</span></span>
                                                                               </td>
                                                                               <td>
                                                                                   <asp:TextBox ID="txtRemarks2" runat="server" TextMode="MultiLine" Rows="4" Columns="50" MaxLength="250"></asp:TextBox>
                                                                               </td>
                                                                           </tr>
                                                                       </table>
                                                                   </td>
                                                               </tr>
                                                           </table>
                                                       </td>
                                                   </tr>
                                               </table>
                                           </td>
                                       </tr>
                                         <asp:HiddenField ID="ImeiId" runat="server" Value='' />

                                        <tr>
                                            <td>
                                                <h2></h2>
                                            </td>

                                        </tr>

                                        <tr>
                                            <td colspan="6">
                                                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btnadd"/>
                                                <asp:Button ID="btnCancel" runat="server" Text="Close" CssClass="btn" OnClientClick="closeWindow();" />
                                                <asp:Button ID="btnApprove" runat="server" Text="Approve" cssClass="btn"/>
                                                <asp:Button ID="btnReject" runat="server" Text="Reject" cssClass="btn"/>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Label ID="lblrtclose" runat="server" Font-Bold="true" ForeColor="red" Visible="false"></asp:Label>
                </td>
            </tr>

             <tr>
     <td>
         <h2></h2>
     </td>

 </tr>

        <tr>
            <asp:GridView ID="Imeitbl" runat="server" AutoGenerateColumns="False" CssClass="centered"
                BorderWidth="1" CellPadding="5" CellSpacing="0" Width="100%">
                <Columns>
                    <asp:BoundField DataField="SrNo" HeaderText="Sr No" />
                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" />
                    <asp:BoundField DataField="RejectedReason" HeaderText="Rejected Reason" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" />
                    <asp:BoundField DataField="AddedOn" HeaderText="Added On" />
                    <asp:BoundField DataField="AddedBy" HeaderText="Added By" />
                    <asp:BoundField DataField="EndOn" HeaderText="End On" />
                    <asp:BoundField DataField="EndBy" HeaderText="End By" />
                    <asp:BoundField DataField="status" HeaderText="Status" />
                    <asp:BoundField DataField="approve_rejected_remarks" HeaderText="App/Rej Remarks" />
                    <asp:BoundField DataField="approve_rejeted_by" HeaderText="App/Rej By" />
                    <asp:BoundField DataField="approve_rejected_on" HeaderText="App/Rej On" />
                </Columns>
            </asp:GridView>
       </tr>



        </table>
    </form>

  

</body>
</html>
