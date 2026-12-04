# Integrasi REST API dengan MongoDB Atlas

## Deskripsi Project
Project ini merupakan aplikasi REST API menggunakan Express.js dan MongoDB Atlas untuk mengelola data barang (items) dengan metode CRUD.

Data disimpan secara permanen menggunakan MongoDB Atlas.

## Teknologi
- Node.js
- Express.js
- MongoDB Atlas
- Mongoose
- dotenv
- Postman

## Struktur Project

```text
project-express-mongodb/
├── models/
│   └── Item.js
├── screenshots/
├── .env
├── .gitignore
├── server.js
├── package.json
├── package-lock.json
└── README.md
```

## Instalasi

Install dependencies:

```bash
npm install
```

Buat file `.env`:

```env
PORT=3000
MONGODB_URI=mongodb+srv://USERNAME:PASSWORD@cluster.mongodb.net/db_items
```

Ganti connection string sesuai konfigurasi MongoDB Atlas.

## Menjalankan Aplikasi

```bash
npm run dev
```

Server berjalan pada:

```text
http://localhost:3000
```

## Database

Database: `db_items`

Collection: `Item`

Struktur dokumen:

```json
{
  "_id": "ObjectId otomatis MongoDB",
  "nama": "Keyboard",
  "harga": 300000,
  "createdAt": "Timestamp otomatis",
  "updatedAt": "Timestamp otomatis"
}
```

Field `_id` dibuat otomatis oleh MongoDB, sedangkan `createdAt` dan `updatedAt` dikelola oleh Mongoose melalui timestamps.

## Dokumentasi Endpoint

| Method | Endpoint | Fungsi |
|---|---|---|
| GET | /api/items | Menampilkan semua item |
| GET | /api/items/:id | Menampilkan item berdasarkan ID |
| POST | /api/items | Menambahkan item |
| PUT | /api/items/:id | Memperbarui item |
| DELETE | /api/items/:id | Menghapus item |

### POST Request

Endpoint: `/api/items`

```json
{
  "nama": "Keyboard",
  "harga": 300000
}
```

### PUT Request

Endpoint: `/api/items/:id`

```json
{
  "harga": 7500000
}
```

## Pengujian

Pengujian dilakukan menggunakan Postman dengan lima request:

1. GET semua data.
2. GET data berdasarkan ID.
3. POST menambahkan Keyboard.
4. PUT mengubah harga Laptop.
5. DELETE menghapus Mouse.

## Pengujian Permanensi

Server dihentikan dan dijalankan kembali menggunakan `npm run dev`.

Hasil pengujian menunjukkan bahwa data tetap tersimpan di MongoDB Atlas setelah server direstart.

## Screenshot

Folder `screenshots` berisi:

1. 01-GET-ALL.png
2. 02-GET-BY-ID.png
3. 03-POST-ITEM.png
4. 04-PUT-ITEM.png
5. 05-DELETE-ITEM.png
6. 06-MONGODB-ATLAS.png

## Keamanan

File `.env` berisi informasi koneksi database dan tidak boleh diunggah ke repository GitHub.

File `.env` telah dimasukkan ke `.gitignore`.

## Kesimpulan

REST API Express.js berhasil diintegrasikan dengan MongoDB Atlas. Operasi CRUD dapat dilakukan menggunakan Postman, ID dibuat otomatis oleh MongoDB, timestamp dikelola oleh Mongoose, dan data tetap tersimpan meskipun server direstart.