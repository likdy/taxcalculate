const fs = require('fs');
const path = require('path');

function copyDirSync(src, dest) {
    if (!fs.existsSync(dest)) {
        fs.mkdirSync(dest, { recursive: true });
    }
    const entries = fs.readdirSync(src, { withFileTypes: true });
    for (const entry of entries) {
        const srcPath = path.join(src, entry.name);
        const destPath = path.join(dest, entry.name);
        if (entry.isDirectory()) {
            copyDirSync(srcPath, destPath);
        } else {
            fs.copyFileSync(srcPath, destPath);
        }
    }
}

const targetDirs = ['dist', 'public', 'wwwroot'];

targetDirs.forEach(target => {
    const outDir = path.join(__dirname, target);
    if (!fs.existsSync(outDir)) {
        fs.mkdirSync(outDir, { recursive: true });
    }

    // Clean flat HTML files & assets
    const filesToCopy = [
        'index.html',
        'five-percent.html',
        'test-cases.html',
        '404.html',
        'favicon.ico',
        '_headers'
    ];

    filesToCopy.forEach(file => {
        const srcFile = path.join(__dirname, file);
        if (fs.existsSync(srcFile)) {
            fs.copyFileSync(srcFile, path.join(outDir, file));
        }
    });

    // Copy asset folders
    ['css', 'js', 'images', 'lib'].forEach(folder => {
        const srcFolder = path.join(__dirname, folder);
        if (fs.existsSync(srcFolder)) {
            copyDirSync(srcFolder, path.join(outDir, folder));
        }
    });

    console.log(`Successfully built clean static assets in /${target}`);
});
