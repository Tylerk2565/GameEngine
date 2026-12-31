#version 330 core

in vec3 vColor;
in vec2 vTextureCoord;
in vec3 vNormal;

uniform sampler2D uTexture;
uniform vec3 uLightDirection;

out vec4 FragColor;

void main() 
{
	vec3 normal = normalize(vNormal);
	vec3 lightDir = normalize(-uLightDirection);

	float ambient = 0.2;
	float diffuse = max(dot(normal, lightDir), 0.0);
	float lighting = ambient + diffuse * 0.8;

	vec4 texColor = texture(uTexture, vTextureCoord);

	FragColor = vec4(texColor.rgb * lighting, texColor.a);
}