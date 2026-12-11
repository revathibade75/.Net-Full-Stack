class WhatsappOldVersion{
    sendMessage():void{
        console.log("User send Text Message, images, contact, put status, voice call, video call");
        
    }
}
class WhatsappNewVersion extends WhatsappOldVersion{
    sendMessage(): void {
        super.sendMessage()
        console.log("Payment transactions , meta AI, status UI...");
        
        
    }
}

let v1=new WhatsappNewVersion()
v1.sendMessage()