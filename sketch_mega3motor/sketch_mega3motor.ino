const int dirA = 8;    const int pulseA = 9;
const int dirB = 10;   const int pulseB = 11;
const int dirC = 12;   const int pulseC = 13;

void setup() {
  // توحيد كل السرعات على 115200 لمنع السيريال السريع والمربعات 🎯
  Serial.begin(115200);   
  Serial2.begin(115200);  // متصل بالـ ESP32 على دبابيس 16 و 17
  
  pinMode(dirA, OUTPUT);  pinMode(pulseA, OUTPUT);
  pinMode(dirB, OUTPUT);  pinMode(pulseB, OUTPUT);
  pinMode(dirC, OUTPUT);  pinMode(pulseC, OUTPUT);

  Serial.println("Mega Ready - Listening on Serial2 (115200)...");
}

void loop() {
  if (Serial2.available() > 0) {
    char input = Serial2.read();
    
    // طباعة الحرف المستلم للتأكد إنه مقروء صح 
    Serial.print("Received from ESP32: "); Serial.println(input);
    
    if (input == '1') {
      Serial.println("\n>> Executing Long Sequence <<");
      
      // 1. موتور (أ) - مدة طويلة
      Serial.println("Running Motor A...");
      digitalWrite(dirA, HIGH); 
      for(int i = 0; i < 2500; i++) { 
        digitalWrite(pulseA, HIGH); delayMicroseconds(1200);
        digitalWrite(pulseA, LOW);  delayMicroseconds(1200);
      }
      delay(1500); 
      
      // 2. موتور (ب) - مدة متوسطة
      Serial.println("Running Motor B...");
      digitalWrite(dirB, HIGH);
      for(int i = 0; i < 1200; i++) { 
        digitalWrite(pulseB, HIGH); delayMicroseconds(1200);
        digitalWrite(pulseB, LOW);  delayMicroseconds(1200);
      }
      delay(1500); 

      // 3. عودة موتور (أ) - مدة طويلة لورا
      Serial.println("Running Motor A Backwards...");
      digitalWrite(dirA, LOW); 
      for(int i = 0; i < 2500; i++) { 
        digitalWrite(pulseA, HIGH); delayMicroseconds(1200);
        digitalWrite(pulseA, LOW);  delayMicroseconds(1200);
      }
      delay(1500);

      // 4. موتور (جـ) - مدة طويلة
      Serial.println("Running Motor C...");
      digitalWrite(dirC, HIGH);
      for(int i = 0; i < 1800; i++) { 
        digitalWrite(pulseC, HIGH); delayMicroseconds(1200);
        digitalWrite(pulseC, LOW);  delayMicroseconds(1200);
      }
      
      Serial.println(">> Long Sequence Done <<");
    }
  }
}