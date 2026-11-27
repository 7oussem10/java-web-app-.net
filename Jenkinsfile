node {
    def buildNumber = env.BUILD_NUMBER
    def image = "dockerhandson/dotnet-web-app"

    stage('SCM Checkout') {
        git url: 'https://github.com/MithunTechnologiesDevOps/java-web-app-docker.git', branch: 'master'
    }

    stage('Build .NET Docker Image') {
        sh "docker build -t ${image}:${buildNumber} ."
    }

    stage('Push Docker Image') {
        withCredentials([string(credentialsId: 'Docker_Hub_Pwd', variable: 'Docker_Hub_Pwd')]) {
            sh 'echo "$Docker_Hub_Pwd" | docker login -u dockerhandson --password-stdin'
        }
        sh "docker push ${image}:${buildNumber}"
    }

    stage('Run Docker Image In Dev Server') {
        def dockerRun = "docker run -d -p 8080:8080 --name dotnet-web-app ${image}:${buildNumber}"

        sshagent(['DOCKER_SERVER']) {
            sh 'ssh -o StrictHostKeyChecking=no ubuntu@172.31.20.72 docker stop dotnet-web-app || true'
            sh 'ssh ubuntu@172.31.20.72 docker rm dotnet-web-app || true'
            sh "ssh ubuntu@172.31.20.72 ${dockerRun}"
        }
    }
}
