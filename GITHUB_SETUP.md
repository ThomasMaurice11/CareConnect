# GitHub Setup Guide

Follow these steps to upload your project to GitHub:

## Step 1: Create a GitHub Repository

1. Go to https://github.com
2. Click the "+" icon in the top right
3. Select "New repository"
4. Name it (e.g., "CareConnect" or "healthcare-booking-platform")
5. **DO NOT** initialize with README, .gitignore, or license (we already have these)
6. Click "Create repository"

## Step 2: Initialize Git and Push (Run these commands)

Open PowerShell or Command Prompt in the project root and run:

```powershell
# Navigate to project root
cd "D:\data\new data\Desktop\GP Tony"

# Initialize git repository
git init

# Add all files
git add .

# Create initial commit
git commit -m "Initial commit: CareConnect healthcare booking platform"

# Add your GitHub repository as remote (replace YOUR_USERNAME and YOUR_REPO_NAME)
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git

# Rename main branch (if needed)
git branch -M main

# Push to GitHub
git push -u origin main
```

## Alternative: Using GitHub CLI

If you have GitHub CLI installed:

```powershell
gh repo create YOUR_REPO_NAME --public --source=. --remote=origin --push
```

## Important Notes

- Replace `YOUR_USERNAME` with your GitHub username
- Replace `YOUR_REPO_NAME` with your repository name
- If you haven't configured git, you may need to set your name and email first:
  ```powershell
  git config --global user.name "Your Name"
  git config --global user.email "your.email@example.com"
  ```

## What Gets Uploaded

The `.gitignore` file ensures these are **NOT** uploaded:
- `node_modules/` folders
- `bin/` and `obj/` build folders
- `.env` files with secrets
- Log files
- IDE configuration files

## Troubleshooting

### Authentication Issues
If you get authentication errors, you may need to:
- Use a Personal Access Token instead of password
- Set up SSH keys
- Use GitHub Desktop app

### Large Files
If you have large files, consider using Git LFS:
```powershell
git lfs install
git lfs track "*.jpg"
git lfs track "*.png"
```

