<%@ Page Language="vb" AutoEventWireup="false" Inherits="PropertyWizard.PropertyWizard" CodeFile="PropertyWizard.aspx.vb" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<HTML>
	<HEAD>
		<title>WebForm1</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<body>
		<form id="Form1" method="post" runat="server">
			<asp:checkboxlist id="cblisttable" style="Z-INDEX: 101; LEFT: 80px; POSITION: absolute; TOP: 96px"
				runat="server" ForeColor="Blue" BorderStyle="Double" DataValueField="id" DataTextField="name"
				Height="265px" AutoPostBack="True"></asp:checkboxlist>
			<asp:TextBox id="txtcollectionname" style="Z-INDEX: 111; LEFT: 560px; POSITION: absolute; TOP: 280px"
				runat="server" Width="64px">Collection</asp:TextBox>
			<asp:TextBox id="TextBox2" style="Z-INDEX: 110; LEFT: 560px; POSITION: absolute; TOP: 216px"
				runat="server" Width="152px"></asp:TextBox><asp:checkboxlist id="dblistcoloum" style="Z-INDEX: 104; LEFT: 264px; POSITION: absolute; TOP: 104px"
				runat="server" ForeColor="Blue" BorderStyle="Double" DataValueField="id" DataTextField="name" Height="208px"></asp:checkboxlist><asp:label id="Label2" style="Z-INDEX: 103; LEFT: 272px; POSITION: absolute; TOP: 56px" runat="server"
				ForeColor="Blue" Height="32px" Font-Bold="True" Width="96px">Coloum  Name</asp:label><asp:label id="Label1" style="Z-INDEX: 102; LEFT: 80px; POSITION: absolute; TOP: 56px" runat="server"
				ForeColor="Blue" Height="32px" Font-Bold="True" Width="96px">Table Name</asp:label>
			<asp:Button id="Button1" style="Z-INDEX: 105; LEFT: 424px; POSITION: absolute; TOP: 104px" runat="server"
				Height="40px" Font-Bold="True" Width="128px" Text="Generate File"></asp:Button>
			<asp:CheckBox id="CheckBox1" style="Z-INDEX: 106; LEFT: 440px; POSITION: absolute; TOP: 176px"
				runat="server" Height="24px" Width="88px" Text="Select All" AutoPostBack="True"></asp:CheckBox>
			<asp:Button id="Button2" style="Z-INDEX: 107; LEFT: 416px; POSITION: absolute; TOP: 216px" runat="server"
				Text="CreateParameter" Width="128px"></asp:Button>
			<asp:Button id="Button3" style="Z-INDEX: 108; LEFT: 416px; POSITION: absolute; TOP: 256px" runat="server"
				Width="136px" Text="CreateGetFunction"></asp:Button>
			<asp:TextBox id="txtgetfunction" style="Z-INDEX: 109; LEFT: 560px; POSITION: absolute; TOP: 256px"
				runat="server" Width="152px">Get</asp:TextBox>
			<asp:Label id="Label3" style="Z-INDEX: 112; LEFT: 632px; POSITION: absolute; TOP: 280px" runat="server"
				Width="48px">+Collection</asp:Label>
			<asp:Button id="Button4" style="Z-INDEX: 113; LEFT: 376px; POSITION: absolute; TOP: 408px" runat="server"
				Text="Button"></asp:Button>
			<asp:Button id="Button5" style="Z-INDEX: 114; LEFT: 504px; POSITION: absolute; TOP: 416px" runat="server"
				Text="Button"></asp:Button></form>
	</body>
</HTML>
