# Testarea Manuală - Aplicația Library

## Tabelul 1.1 - Testarea Componentelor Aplicației

| Nr. Test | Componentă/Formular | Buton/Acțiune | Date Introduse | Acțiune Realizată | Rezultat Așteptat | Rezultat Primit | Status | Concluzii |
|----------|-------------------|---------------|-----------------|------------------|-------------------|-----------------|--------|-----------|
| 1.1 | LoginForm | Butonul Login | Email valid, Parolă validă | Click pe Login | Se deschide MainForm | | | |
| 1.2 | LoginForm | Butonul Login | Email invalid, Parolă orice | Click pe Login | Se afișează mesaj de eroare | | | |
| 1.3 | LoginForm | Butonul Login | Email valid, Parolă invalidă | Click pe Login | Se afișează mesaj "Parolă greșită" | | | |
| 1.4 | LoginForm | Butonul Register | N/A | Click pe Register | Se deschide RegisterForm | | | |
| 1.5 | LoginForm | Câmpul Email | test@email.com | Introduc email | Se permite introducerea textului | | | |
| 1.6 | LoginForm | Câmpul Parolă | password123 | Introduc parolă | Se ascunde textul (***) | | | |
| 2.1 | RegisterForm | Butonul Register | Nume, Email, Parolă valide | Click Register | Se creează cont nou și se revine la LoginForm | | | |
| 2.2 | RegisterForm | Butonul Register | Email existent | Click Register | Se afișează eroare "Email deja înregistrat" | | | |
| 2.3 | RegisterForm | Butonul Register | Câmpuri goale | Click Register | Se afișează eroare "Câmpuri obligatorii" | | | |
| 2.4 | RegisterForm | Butonul Back/Cancel | N/A | Click Back | Se revine la LoginForm fără salvare | | | |
| 2.5 | RegisterForm | Câmpul Nume | John Doe | Introduc nume | Se permite introducerea | | | |
| 2.6 | RegisterForm | Câmpul Email | newuser@email.com | Introduc email | Se permite introducerea | | | |
| 2.7 | RegisterForm | Câmpul Parolă | pass123 | Introduc parolă | Se ascunde textul | | | |
| 3.1 | MainForm | Butonul "Adaugă Carte" | Titlu, Autor, ISBN, An | Click Adaugă | Se deschide dialog sau formular de adăugare | | | |
| 3.2 | MainForm | Butonul "Editează Carte" | Selectez carte din listă | Click Editează | Se deschide formular de editare cu date pre-completate | | | |
| 3.3 | MainForm | Butonul "Șterge Carte" | Selectez carte din listă | Click Șterge | Se cere confirmare, după care se șterge cartea | | | |
| 3.4 | MainForm | Butonul "Caută Carte" | Introduc titlu/autor | Click Caută | Se filtrează lista cărților după criteriu | | | |
| 3.5 | MainForm | Lista Cărți | N/A | Visualizez | Se afișează toate cărțile din bază de date | | | |
| 3.6 | MainForm | Butonul "Logout" | N/A | Click Logout | Se revine la LoginForm | | | |
| 3.7 | MainForm | Butonul "Refacere Lista" | N/A | Click | Se reîncarcă lista cărților din baza de date | | | |
| 3.8 | MainForm | Butonul "Profil Utilizator" | N/A | Click | Se deschide UserForm cu datele utilizatorului | | | |
| 4.1 | BookDetailsForm | Afișare Detalii | Selectez carte | Se deschide formular | Se afișează: Titlu, Autor, ISBN, An, Descriere | | | |
| 4.2 | BookDetailsForm | Butonul "Împrumut" | Carte selectată | Click Împrumut | Se deschide FrmBorrowDialog | | | |
| 4.3 | BookDetailsForm | Butonul "Intoarcere" | Carte selectată (împrumutată) | Click Intoarcere | Se marchează cartea ca disponibilă | | | |
| 4.4 | BookDetailsForm | Butonul "Inchidere" | N/A | Click | Se închide formular și revine la MainForm | | | |
| 5.1 | FrmBorrowDialog | Butonul "Confirmare Împrumut" | Carte selectată | Click | Se adaugă înregistrare în baza de date | | | |
| 5.2 | FrmBorrowDialog | Câmpul "Data Restituire" | Data viitoare | Selectez dată | Se permite alegerea datei | | | |
| 5.3 | FrmBorrowDialog | Butonul "Anulare" | N/A | Click | Se revine la BookDetailsForm fără salvare | | | |
| 5.4 | FrmBorrowDialog | Validare Date | Data restituire < data împrumutului | Se validează | Se afișează eroare "Data invalidă" | | | |
| 6.1 | UserForm | Afișare Profil | User conectat | Se deschide | Se afișează: Nume, Email, Cartele Împrumutate | | | |
| 6.2 | UserForm | Butonul "Editează Profil" | User conectat | Click | Se permite editarea datelor personale | | | |
| 6.3 | UserForm | Butonul "Salvează" | Modificări la profil | Click | Se salvează modificările în baza de date | | | |
| 6.4 | UserForm | Butonul "Anulare" | Modificări nesalvate | Click | Se anulează modificările | | | |
| 6.5 | UserForm | Butonul "Intoarcere" | N/A | Click | Se revine la MainForm | | | |
| 7.1 | AdminForm | Accesare | User admin conectat | Click pe Admin Panel | Se deschide AdminForm | | | |
| 7.2 | AdminForm | Butonul "Gestionează Utilizatori" | N/A | Click | Se afișează lista utilizatorilor | | | |
| 7.3 | AdminForm | Butonul "Șterge Utilizator" | Selectez utilizator | Click | Se cere confirmare și se șterge utilizatorul | | | |
| 7.4 | AdminForm | Butonul "Gestionează Cărți" | N/A | Click | Se afișează lista tuturor cărților | | | |
| 7.5 | AdminForm | Butonul "Rapoarte" | N/A | Click | Se generează rapoarte despre: cărți împrumutate, utilizatori activi | | | |
| 7.6 | AdminForm | Butonul "Setări" | N/A | Click | Se deschide formular de setări | | | |
| 7.7 | AdminForm | Butonul "Logout" | N/A | Click | Se revine la LoginForm | | | |
| 8.1 | Baza de Date | Conexiune | Aplicația pornește | Se conectează la baza de date | Conexiunea este stabilită cu succes | | | |
| 8.2 | Baza de Date | Citire Date | SELECT * FROM Books | Se execută interogare | Se returnează toate cărțile din tabel | | | |
| 8.3 | Baza de Date | Adăugare Carte | INSERT cu date valide | Se adaugă o carte nouă | Înregistrarea apare în tabel și în interfață | | | |
| 8.4 | Baza de Date | Ștergere Carte | DELETE din tabel | Se șterge o carte | Cartea dispare din baza de date și interfață | | | |
| 8.5 | Baza de Date | Ștergere Utilizator | DELETE din tabel Users | Se șterge utilizator | Utilizatorul dispare și cărțile sale sunt marcate ca disponibile | | | |
| 9.1 | Validare Input | Câmp Text Gol | N/A | Clic pe buton fără text | Se afișează mesaj "Câmp obligatoriu" | | | |
| 9.2 | Validare Input | Email Invalid | test@invalid | Click pe Login/Register | Se afișează eroare "Email invalid" | | | |
| 9.3 | Validare Input | ISBN Invalid | ABC123 | Adaugă carte | Se afișează eroare "ISBN trebuie să conțină 10-13 cifre" | | | |
| 9.4 | Validare Input | An Invalid | 1800 | Adaugă carte | Se afișează eroare "Anul trebuie să fie între 1900 și 2026" | | | |
| 10.1 | Performanță | Încărcare Lista Cărți | >1000 cărți | Click Refacere | Aplicația rămâne responsivă, timp < 2 secunde | | | |
| 10.2 | Performanță | Caută Carte | >1000 cărți | Click Caută | Rezultatele se afișează în < 1 secundă | | | |
| 10.3 | Securitate | SQL Injection | Introduc: '); DROP TABLE Books;-- | Click Caută | Interogarea nu se execută, se afișează eroare | | | |
| 10.4 | Securitate | Parolă Criptată | Vizualizez baza de date | Parola utilizatorului | Parola nu este stocată ca text clar, ci criptată | | | |

---

## Concluzii și Observații

### Coloană Status: PASS / FAIL / N/A
- **PASS**: Funcția funcționează conform așteptărilor
- **FAIL**: Funcția nu funcționează sau produce erori
- **N/A**: Nu este aplicabil

### Notă Importantă
Testarea manuală nu modifică codul sursă al aplicației. Toți parametrii de testare sunt completați **după** executarea testului, nu înainte.

---

**Dată testare**: _______________
**Tester**: _______________
**Versiune Aplicație**: _______________
