	var NoOffFirstLineMenus=4;			// Number of first level items
	var LowBgColor='#eeeeee'//'#ffffff'//'#d4d0c8'//'#336666'; //'#3366CC';		// Background color when mouse is not over
	var LowSubBgColor='#eeeeee'//'#a5acb2'//'#eeeeee'//'#6F7A6C'//'#d4d0c8'//'#336666';//'#3366CC';			// Background color when mouse is not over on subs
	var HighBgColor='#8CAEE1'//'#330099'///'#a3c6c6';//'#7999ff';			// Background color when mouse is over
	var HighSubBgColor='#8CAEE1'//'#330099'//'#7ba2a5';//'#3399ff';			// Background color when mouse is over on subs
	var FontLowColor='#000000';			// Font color when mouse is not over
	var FontSubLowColor='black';			// Font color subs when mouse is not over
	var FontHighColor='#000000';			// Font color when mouse is over
	var FontSubHighColor='white';			// Font color subs when mouse is over
	var BorderColor='';			// Border color
	var BorderSubColor='#a5acb2'//'#000000';			// Border color for subs
	var BorderWidth=0;				// Border width
	var BorderBtwnElmnts=1;			// Border between elements 1 or 0
	var FontFamily="verdana,arial,Tahoma,comic sans ms,technical"	// Font family menu items
	var FontSize=10;				// Font size menu items
	var FontBold=1;				// Bold menu items 1 or 0
	var FontItalic=0;				// Italic menu items 1 or 0
	var MenuTextCentered='left';			// Item text position 'left', 'center' or 'right'
	var MenuCentered='left';			// Menu horizontal position 'left', 'center' or 'right'
	var MenuVerticalCentered='top';		// Menu vertical position 'top', 'middle','bottom' or static
	var ChildOverlap=.2;				// horizontal overlap child/ parent
	var ChildVerticalOverlap=.2;			// vertical overlap child/ parent
	var StartTop=90;				// Menu offset x coordinate
	var StartLeft=5;				// Menu offset y coordinate
	var VerCorrect=0;				// Multiple frames y correction
	var HorCorrect=0;				// Multiple frames x correction
	var LeftPaddng=0;				// Left padding
	var TopPaddng=0;				// Top padding
	var FirstLineHorizontal=0;			// SET TO 1 FOR HORIZONTAL MENU, 0 FOR VERTICAL
	var MenuFramesVertical=1;			// Frames in cols or rows 1 or 0
	var DissapearDelay=300;			// delay before menu folds in
	var TakeOverBgColor=1;			// Menu frame takes over background color subitem frame
	var FirstLineFrame='navig';			// Frame where first level appears
	var SecLineFrame='space';			// Frame where sub levels appear
	var DocTargetFrame='space';			// Frame where target documents appear
	var TargetLoc='';				// span id for relative positioning
	var HideTop=0;				// Hide first level when loading new document 1 or 0
	var MenuWrap=1;				// enables/ disables menu wrap 1 or 0
	var RightToLeft=0;				// enables/ disables right to left unfold 1 or 0
	var UnfoldsOnClick=0;			// Level 1 unfolds onclick/ onmouseover
	var WebMasterCheck=0;			// menu tree checking on or off 1 or 0
	var ShowArrow=1;				// Uses arrow gifs when 1
	var KeepHilite=1;				// Keep selected path highligthed
	var tri = url + "/images/tri.gif";
	var tridown = url +  "/images/trileft.gif";
	var trileft = url + "/images/trileft.gif";
	var Arrws=[ tri,5,10,tridown,10,5,trileft,5,10];	// Arrow source, width and height


function BeforeStart(){return}
function AfterBuild(){return}
function BeforeFirstOpen(){return}
function AfterCloseAll(){return}


// Menu tree
//	MenuX=new Array(Text to show, Link, background image (optional), number of sub elements, height, width);
//	For rollover images set "Text to show" to:  "rollover:Image1.jpg:Image2.jpg"

Menu1=new Array("<img src=" + url+ "/images/db.gif border=0>Master","","",24,20,140);
	Menu1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Alarm Company",url+"/Masters/editalarmcompany.aspx","",0,20,145);
	Menu1_2=new Array("<img src=" + url+ "/images/db.gif border=0>Alarm Co.Emp",url+"/Masters/editalarmcompanyemployees.aspx","",0,20,145);
	Menu1_3=new Array("<img src=" + url+ "/images/db.gif border=0>Atm",url+"/Masters/editatm.aspx","",0,20,145);
	Menu1_4=new Array("<img src=" + url+ "/images/db.gif border=0>Atm Model",url+"/Masters/editatmmodel.aspx","",0,20,145);
	Menu1_5=new Array("<img src=" + url+ "/images/db.gif border=0>Authority",url+"/Masters/editauthority.aspx","",0,20,145);
	Menu1_6=new Array("<img src=" + url+ "/images/db.gif border=0>Branch",url+"/Masters/editbranch.aspx","",0,20,145);
	Menu1_7=new Array("<img src=" + url+ "/images/db.gif border=0>Branch Emp",url+"/Masters/editbranchemployees.aspx","",0,20,145);
	Menu1_8=new Array("<img src=" + url+ "/images/db.gif border=0>Call Class Code",url+"/Masters/editcallclasscode.aspx","",0,20,145);
	Menu1_9=new Array("<img src=" + url+ "/images/db.gif border=0>City",url+"/Masters/editcity.aspx","",0,20,145);
	Menu1_10=new Array("<img src=" + url+ "/images/db.gif border=0>Combo Access",url+"/Masters/editcomboaccess.aspx","",0,20,145);
	Menu1_11=new Array("<img src=" + url+ "/images/db.gif border=0>Customers",url+"/Masters/editcustomer.aspx","",0,20,145);
	Menu1_12=new Array("<img src=" + url+ "/images/db.gif border=0>Dispatch Group",url+"/Masters/editdispatchgroup.aspx","",0,20,145);
	Menu1_13=new Array("<img src=" + url+ "/images/db.gif border=0>Network",url+"/Masters/editnetwork.aspx","",0,20,145);
	Menu1_14=new Array("<img src=" + url+ "/images/db.gif border=0>Network Queue",url+"/Masters/editnetworkqueue.aspx","",0,20,145);
	Menu1_15=new Array("<img src=" + url+ "/images/db.gif border=0>Problem Code",url+"/Masters/editproblemcode.aspx","",0,20,145);
	Menu1_16=new Array("<img src=" + url+ "/images/db.gif border=0>Problem Solution Code",url+"/Masters/editproblemsolutioncode.aspx","",0,20,145);
	Menu1_17=new Array("<img src=" + url+ "/images/db.gif border=0>Security",url+"/Masters/editsecurity.aspx","",0,20,145);
	Menu1_18=new Array("<img src=" + url+ "/images/db.gif border=0>Service",url+"/Masters/editservice.aspx","",0,20,145);
	Menu1_19=new Array("<img src=" + url+ "/images/db.gif border=0>Solution Code",url+"/Masters/editsolutioncode.aspx","",0,20,145);
	Menu1_20=new Array("<img src=" + url+ "/images/db.gif border=0>State",url+"/Masters/editstate.aspx","",0,20,145);
	Menu1_21=new Array("<img src=" + url+ "/images/db.gif border=0>Status",url+"/Masters/editstatus.aspx","",0,20,145);
	Menu1_22=new Array("<img src=" + url+ "/images/db.gif border=0>Tech Companay",url+"/Masters/edittechcompany.aspx","",0,20,145);
	Menu1_23=new Array("<img src=" + url+ "/images/db.gif border=0>Tech Co Emp",url+"/Masters/edittechcompanyemployees.aspx","",0,20,145);
	Menu1_24=new Array("<img src=" + url+ "/images/db.gif border=0>Vehicle",url+"/Masters/editvehicle.aspx","",0,20,145);
	
		
Menu2=new Array("<img src=" + url+ "/images/db.gif border=0>Master Run","#","",2,20,160);
	Menu2_1=new Array("<img src=" + url+ "/images/db.gif border=0>Master Run",url+"/run/masterrun.aspx","",0,20,145);
	Menu2_2=new Array("<img src=" + url+ "/images/db.gif border=0>Master Run Atm",url+"/run/masterrunatm.aspx","",0,20,145);
	
Menu3=new Array("<img src=" + url+ "/images/db.gif border=0>Daily Run","#","",3,20,160);
	Menu3_1=new Array("<img src=" + url+ "/images/db.gif border=0>Create Daily Run",url+"/run/dailyrun.aspx","",0,20,145);
	Menu3_2=new Array("<img src=" + url+ "/images/db.gif border=0>Daily Run Control",url+"/run/dailyruncontrol.aspx","",0,20,145);
	Menu3_3=new Array("<img src=" + url+ "/images/db.gif border=0>Run Atm",url+"/run/masterrunatm.aspx","",0,20,145);


Menu4=new Array("<img src=" + url+ "/images/db.gif border=0>Dispatch","#","",3,20,160);
	Menu4_1=new Array("<img src=" + url+ "/images/db.gif border=0>DispatchList",url+"/dispatch/dispatch.aspx","",0,20,145);
	Menu4_2=new Array("<img src=" + url+ "/images/db.gif border=0>Call Open/Close",url+"/dispatch/dispatchopenclose.aspx","",0,20,145);
	Menu4_3=new Array("<img src=" + url+ "/images/db.gif border=0>Open Call by Cust",url+"/dispatch/opencallbycustomer.aspx","",0,20,145);

	
	