#version 330 core

layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec3 aColor;
layout (location = 2) in vec2 aTextureCoord;
layout (location = 3) in vec3 aNormal;

uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;

out vec3 vColor;
out vec2 vTextureCoord;
out vec3 vNormal;

void main() 
{
	gl_Position = vec4(aPosition, 1.0) * uModel * uView * uProjection;

	vColor = aColor;
	vTextureCoord = aTextureCoord;
	vNormal = aNormal * transpose(inverse(mat3(uModel)));
}