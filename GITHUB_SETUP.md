# GitHub Setup Guide

This guide provides step-by-step instructions for pushing your Book Management API project to GitHub.

## Prerequisites

- GitHub account (create one at https://github.com if you don't have one)
- Git installed on your system
- Local repository already initialized (✅ Already done!)

## Step-by-Step Instructions

### Step 1: Create a New Repository on GitHub

1. **Log in to GitHub** at https://github.com
2. **Click the "+" icon** in the top-right corner
3. **Select "New repository"**

### Step 2: Configure Repository Details

Fill in the following information:

| Field | Value | Notes |
|-------|-------|-------|
| **Repository name** | `BookManagementAPI` | Must match your local folder name |
| **Description** | `A professional ASP.NET Core Web API with CRUD operations and modern UI` | Helps others understand your project |
| **Visibility** | Public or Private | Choose based on your preference |
| **Initialize with** | ✅ Leave unchecked | We already have files locally |

**Important:** Do NOT check any initialization options (README, .gitignore, license) because we have these files locally.

### Step 3: Push to GitHub

After creating the repository, GitHub will display setup instructions. Follow these commands in PowerShell:

```powershell
# Navigate to your project directory
cd c:\Users\divyr\OneDrive\Documents\Desktop\BookStore\BookManagementAPI

# Add GitHub as remote origin (replace YOUR_USERNAME with your actual GitHub username)
git remote add origin https://github.com/YOUR_USERNAME/BookManagementAPI.git

# Rename master branch to main (optional but recommended for modern GitHub)
# git branch -M main

# Push all commits to GitHub
git push -u origin master
```

### Step 4: Verify on GitHub

1. **Go to your GitHub repository** (https://github.com/YOUR_USERNAME/BookManagementAPI)
2. **Verify all files are present**:
   - Controllers/
   - Models/
   - Services/
   - Properties/
   - README.md
   - LICENSE
   - CONTRIBUTING.md
   - .gitignore
   - And more...
3. **Check the commit history** - You should see 3 commits

## Alternative: Using GitHub Desktop (GUI Method)

If you prefer a graphical interface:

1. **Download GitHub Desktop** from https://desktop.github.com
2. **Install and launch** GitHub Desktop
3. **Sign in** with your GitHub account
4. **Click "File" → "Add Local Repository"**
5. **Select your repository folder**:
   ```
   C:\Users\divyr\OneDrive\Documents\Desktop\BookStore\BookManagementAPI
   ```
6. **Click "Publish repository"**
7. **Choose visibility** (Public/Private) and click "Publish"

## Authentication Methods

### Method 1: Personal Access Token (Recommended)

If you encounter authentication issues:

1. **Go to GitHub Settings**:
   - Click your profile icon → Settings
   - Developer settings → Personal access tokens
   - Click "Generate new token"

2. **Configure the token**:
   - **Name**: `BookManagementAPI`
   - **Expiration**: 30 days or longer
   - **Scopes**: Select `repo` (full control of private repositories)
   - Click "Generate token"

3. **Copy the token** and use it as your password when prompted

4. **Store credentials**:
   ```powershell
   # Windows Credential Manager will prompt you on first push
   # Enter your GitHub username and paste the token as password
   ```

### Method 2: SSH Key (Advanced)

For secure, password-free access:

1. **Generate SSH key**:
   ```powershell
   ssh-keygen -t ed25519 -C "your.email@example.com"
   ```

2. **Add to GitHub**:
   - Settings → SSH and GPG keys
   - Click "New SSH key"
   - Paste your public key content

3. **Update remote URL**:
   ```powershell
   git remote remove origin
   git remote add origin git@github.com:YOUR_USERNAME/BookManagementAPI.git
   git push -u origin master
   ```

## After Pushing to GitHub

### Enable GitHub Pages (Optional - for sharing the dashboard)

1. **Go to repository Settings**
2. **Scroll to Pages section**
3. **Source**: Select `master` branch
4. **Folder**: Select `/root`
5. **Save**
6. Your dashboard will be available at: `https://YOUR_USERNAME.github.io/BookManagementAPI/`

### Add Topics

To help others discover your project:

1. Go to repository main page
2. Click "Add topics" (right side, below repo name)
3. Add relevant topics:
   - `aspnet-core`
   - `csharp`
   - `rest-api`
   - `crud-operations`
   - `book-management`
   - `web-api`

### Add Repository Description

1. Click "Edit" next to repository name
2. Add description and website (optional)
3. Save changes

## Troubleshooting

### Authentication Failed

**Error**: `fatal: Authentication failed for 'https://github.com/...'`

**Solution**:
1. Use Personal Access Token instead of password
2. Or switch to SSH authentication
3. Or clear cached credentials: `git credential reject https://github.com`

### Repository Already Exists

**Error**: `error: remote origin already exists`

**Solution**:
```powershell
# Remove existing remote
git remote remove origin

# Add GitHub remote
git remote add origin https://github.com/YOUR_USERNAME/BookManagementAPI.git

# Push
git push -u origin master
```

### Rejected Push

**Error**: `[rejected] master -> master (fetch first)`

**Solution**:
```powershell
# Pull changes first
git pull origin master --allow-unrelated-histories

# Resolve conflicts if any
# Then push again
git push origin master
```

### Case Sensitivity Issues

If pushing fails on file names:

1. **List all files**:
   ```powershell
   git ls-files
   ```

2. **Check for case issues** (Controllers vs controllers)
3. **Fix if needed**:
   ```powershell
   git mv Services services
   git commit -m "Fix directory case sensitivity"
   git push origin master
   ```

## Next Steps

After successfully pushing to GitHub:

1. **Update README**: Replace `yourusername` with your actual GitHub username in the clone URL
2. **Share the project**: Send the GitHub link to friends and colleagues
3. **Monitor feedback**: Watch for issues and discussion from others
4. **Keep it updated**: Remember to commit and push changes regularly

## Commit and Push Workflow (Going Forward)

For future updates:

```powershell
# Make changes to files...

# Check what changed
git status

# Stage changes
git add .

# Commit with message
git commit -m "Description of changes"

# Push to GitHub
git push origin master
```

## GitHub Features to Explore

- **Releases**: Create versions of your project (Settings → Releases)
- **Issues**: Track bugs and feature requests
- **Discussions**: Community conversations
- **Projects**: Organize work with a kanban board
- **Actions**: Automate testing with CI/CD
- **Wiki**: Create project documentation

## Security Best Practices

1. **Never commit**:
   - Passwords or API keys
   - Sensitive configuration
   - Personal information

2. **Use environment variables** for sensitive data
3. **Review .gitignore** before pushing
4. **Keep dependencies updated**
5. **Use strong GitHub authentication**

## Getting Help

- **GitHub Help**: https://docs.github.com
- **GitHub Community**: https://github.community
- **Stack Overflow**: Tag with `github` or `git`

---

**Your repository is now ready to share with the world!** 🚀

For questions or issues with your project, refer to the main README.md and CONTRIBUTING.md files.
