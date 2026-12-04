# REST API – Items

## Deskripsi
Project ini merupakan aplikasi REST API sederhana menggunakan Node.js untuk mengelola data items dengan operasi CRUD (Create, Read, Update, Delete).

## Teknologi
- Node.js
- Nodemon
- Postman

## Instalasi

Clone atau buka folder project, kemudian jalankan:

```bash
npm install
```

## Menjalankan Aplikasi

Jalankan server menggunakan:

```bash
npm run dev
```

Server berjalan pada:

```text
http://localhost:3000
```

## Dokumentasi Endpoint

### 1. GET Semua Items

- Method: GET
- Endpoint: `/api/items`
- Fungsi: Menampilkan seluruh data items.
- Status: 200 OK

### 2. GET Item Berdasarkan ID

- Method: GET
- Endpoint: `/api/items/:id`
- Contoh: `/api/items/1`
- Fungsi: Menampilkan data berdasarkan ID.
- Status: 200 OK atau 404 Not Found

### 3. POST Tambah Item

- Method: POST
- Endpoint: `/api/items`
- Fungsi: Menambahkan item baru.

Request Body:

```json
{
  "nama": "Keyboard",
  "harga": 300000
}
```

- Status: 201 Created

### 4. PUT Update Item

- Method: PUT
- Endpoint: `/api/items/:id`
- Contoh: `/api/items/1`
- Fungsi: Mengubah data item berdasarkan ID.

Request Body:

```json
{
  "harga": 7500000
}
```

- Status: 200 OK

### 5. DELETE Item

- Method: DELETE
- Endpoint: `/api/items/:id`
- Contoh: `/api/items/2`
- Fungsi: Menghapus item berdasarkan ID.
- Status: 200 OK atau 404 Not Found

## Data Awal

```json
[
  {
    "id": 1,
    "nama": "Laptop",
    "harga": 8000000
  },
  {
    "id": 2,
    "nama": "Mouse",
    "harga": 150000
  }
]
```

## Screenshot Pengujian

Dokumentasi pengujian Postman disimpan dalam folder `screenshots`:

1. 01-GET-ALL.png
2. 02-GET-BY-ID.png
3. 03-POST-ITEM.png
4. 04-PUT-ITEM.png
5. 05-DELETE-ITEM.png

## Catatan

Project ini menggunakan penyimpanan data sementara (in-memory), sehingga data akan kembali ke kondisi awal ketika server dijalankan ulang.

## Kesimpulan

REST API berhasil menyediakan lima endpoint untuk operasi CRUD dan dapat diuji menggunakan Postman.
