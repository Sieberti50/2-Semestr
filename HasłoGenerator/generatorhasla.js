const crypto = require('crypto');

const generatePassword = (length = 12) => 
    crypto.randomBytes(length)
        .toString('base64')
        .slice(0, length);

console.log(generatePassword(16));