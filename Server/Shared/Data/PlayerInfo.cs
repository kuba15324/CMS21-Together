using System;
using System.Collections.Generic;

namespace Server.Shared.Data;

[Serializable]
public class PlayerInfo
{
	public string id;
	public Vector3Serializable position;
	public QuaternionSerializable rotation;

	public int playerExp;
	public int playerLevel;
	public int skillPoints;

	public Dictionary<string, List<bool>> skillsInfo = new();

	public void UpdateStats(Vector3Serializable _position, QuaternionSerializable _rotation, int _exp, int _lvl, int points)
	{
		playerExp = _exp;
		playerLevel = _lvl;
		skillPoints = points;
		position = _position;
		rotation = _rotation;
	}

	public void UpdateSkill(string skill_ID, List<bool> skill)
	{
		skillsInfo[skill_ID] = skill;
	}
}