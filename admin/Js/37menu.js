var NoOffFirstLineMenus=3; 
var LowBgColor='#eeeeee';
var LowSubBgColor='#eeeeee';
var HighBgColor='#8CAEE1';
var HighSubBgColor='#8CAEE1';
var FontLowColor='#000000';
var FontSubLowColor='black';
var FontHighColor='#000000';
var FontSubHighColor='white';
var BorderColor='';
var BorderSubColor='#a5acb2';
var BorderWidth=0;
var BorderBtwnElmnts=1;
var FontFamily = "verdana,arial,Tahoma,comic sans ms,technical";
var FontSize=10;
var FontBold=1;
var FontItalic=0;
var MenuTextCentered='left';
var MenuCentered='left';
var MenuVerticalCentered='top';
var ChildOverlap=.2;
var ChildVerticalOverlap=.2;
var StartTop=90;
var StartLeft=5;
var VerCorrect=0;
var HorCorrect=0;
var LeftPaddng=0;
var TopPaddng=0;
var FirstLineHorizontal=0;
var MenuFramesVertical=1;
var DissapearDelay=300;
var TakeOverBgColor=1;
var FirstLineFrame='navig';
var SecLineFrame='space';
var DocTargetFrame='space';
var TargetLoc='';
var HideTop=0;
var MenuWrap=1;
var RightToLeft=0;
var UnfoldsOnClick=0;
var WebMasterCheck=0;
var ShowArrow=1;
var KeepHilite=1;
var tri = url + "/images/tri.gif";
var tridown = url +  "/images/trileft.gif";
var trileft = url + "/images/trileft.gif";
var Arrws=[ tri,5,10,tridown,10,5,trileft,5,10];

 function BeforeStart(){return} 
 function AfterBuild(){return} 
 function BeforeFirstOpen(){return} 
 function AfterCloseAll(){return} 

Menu1=new Array("<img src=" + url+ "/images/db.gif border=0>e-Routing ","","",2,20,140); 
  Menu1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Daily Run","# ","",2,20,250);
      Menu1_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Daily Run Finalization","http://10.195.20.20/bass/run/dr/drlist.aspx ","",0,20,260);
      Menu1_1_2=new Array("<img src=" + url+ "/images/db.gif border=0>Adhoc Run Creation","http://10.195.20.20/bass/run/tr/edittr.aspx  ","",0,20,260);
  Menu1_2=new Array("<img src=" + url+ "/images/db.gif border=0>Route Sheet","# ","",2,20,250);
      Menu1_2_1=new Array("<img src=" + url+ "/images/db.gif border=0>Route Sheet Data Entry","http://10.195.20.20/bass/run/RS/rslist.aspx ","",0,20,260);
      Menu1_2_2=new Array("<img src=" + url+ "/images/db.gif border=0>Rout Sheet Printout","http://10.195.20.20/bass/run/rs/rpt/routesheet.aspx ","",0,20,260);
Menu2=new Array("<img src=" + url+ "/images/db.gif border=0>e-CBR ","","",3,20,140); 
  Menu2_1=new Array("<img src=" + url+ "/images/db.gif border=0>CBR Data Entry","http://10.195.20.20/ecbr/CBRRS/CBRRS.aspx ","",0,20,260);
  Menu2_2=new Array("<img src=" + url+ "/images/db.gif border=0>Cash Withdraw","http://10.195.20.20/ecbr/Cashwithdraw/Cashwithdraw.aspx ","",0,20,260);
  Menu2_3=new Array("<img src=" + url+ "/images/db.gif border=0>CBR Reports","# ","",1,20,250);
      Menu2_3_1=new Array("<img src=" + url+ "/images/db.gif border=0>CBR Report","http://10.195.20.20/ecbr/Report/CBRCriteria.aspx ","",0,20,260);
Menu3=new Array("<img src=" + url+ "/images/db.gif border=0>e-Masters ","","",1,20,140); 
  Menu3_1=new Array("<img src=" + url+ "/images/db.gif border=0>Branch","# ","",1,20,250);
  Menu3_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Holiday","# ","",2,20,250);
      Menu3_1_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Holiday","http://10.195.20.20/bass/management/branch/holiday/Holiday.aspx ","",0,20,260);
      Menu3_1_1_2=new Array("<img src=" + url+ "/images/db.gif border=0>Holiday Allocation","http://10.195.20.20/bass/management/branch/bholiday/branchholiday.aspx ","",0,20,260);

