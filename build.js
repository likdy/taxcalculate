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

function ensureDirAndCopyFile(srcFile, destDir, destFileName = 'index.html') {
    if (!fs.existsSync(destDir)) {
        fs.mkdirSync(destDir, { recursive: true });
    }
    fs.copyFileSync(srcFile, path.join(destDir, destFileName));
}

const targetDirs = ['dist', 'public', 'wwwroot'];

targetDirs.forEach(target => {
    const outDir = path.join(__dirname, target);
    if (!fs.existsSync(outDir)) {
        fs.mkdirSync(outDir, { recursive: true });
    }

    // Copy html and config files
    const filesToCopy = [
        'index.html',
        'five-percent.html',
        'test-cases.html',
        '404.html',
        'favicon.ico',
        '_headers',
        '_redirects'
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

    // Create physical route directories for Clean URLs & MVC Routes
    const indexFile = path.join(__dirname, 'index.html');
    const fivePercentFile = path.join(__dirname, 'five-percent.html');
    const testCasesFile = path.join(__dirname, 'test-cases.html');

    // Five Percent routes
    ensureDirAndCopyFile(fivePercentFile, path.join(outDir, 'five-percent'));
    ensureDirAndCopyFile(fivePercentFile, path.join(outDir, 'FivePercent'));
    ensureDirAndCopyFile(fivePercentFile, path.join(outDir, 'Home', 'FivePercent'));

    // Test Cases routes
    ensureDirAndCopyFile(testCasesFile, path.join(outDir, 'test-cases'));
    ensureDirAndCopyFile(testCasesFile, path.join(outDir, 'TestCases'));
    ensureDirAndCopyFile(testCasesFile, path.join(outDir, 'Home', 'TestCases'));

    // Home / Index routes
    ensureDirAndCopyFile(indexFile, path.join(outDir, 'Home'));
    ensureDirAndCopyFile(indexFile, path.join(outDir, 'Home', 'Index'));

    console.log(`Successfully generated static output & clean routes in /${target}`);
});
