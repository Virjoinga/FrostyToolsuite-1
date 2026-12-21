using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CommunityPortalEntityData")]
	public class CommunityPortalEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CommunityPortal";
		public override dynamic Realm => Data.Realm;

		public CommunityPortalEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

