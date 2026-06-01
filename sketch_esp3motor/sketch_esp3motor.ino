void setup() {
  // توحيد سرعة شاشة الكمبيوتر على 115200
  Serial.begin(115200); 
  
  // تشغيل Serial2 وإجباره على سرعة 115200 الصريحة مع تحديد الدبابيس
  Serial2.begin(115200, SERIAL_8N1, 16, 17); 
  
  delay(2000);
  Serial.println("--- ESP32 Sender Ready (115200) ---");
  Serial.println("Type '1' to start the long sequence.");
}

void loop() {
  if (Serial.available() > 0) {
    char userInput = Serial.read();
    
    if (userInput == '1') {
      Serial.println("\n[ESP32] -> Forwarding '1' to Arduino Mega...");
      Serial2.print('1'); // إرسال الحرف صافي
    }
  }
}